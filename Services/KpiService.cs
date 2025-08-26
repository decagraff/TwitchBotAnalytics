using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using TwitchBotAnalytics.Models;

namespace TwitchBotAnalytics.Services
{
    public class KpiService
    {
        private readonly MongoDbService _mongoDbService;

        public KpiService(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        // Helper method to safely convert BSON values to int
        private int SafeToInt32(BsonValue value)
        {
            if (value.IsBsonNull) return 0;
            if (value.IsInt32) return value.AsInt32;
            if (value.IsInt64) return (int)value.AsInt64;
            if (value.IsDouble) return (int)value.AsDouble;
            if (value.IsDecimal128) return (int)value.AsDecimal128;
            return 0;
        }

        // Helper method to safely convert BSON values to double
        private double SafeToDouble(BsonValue value)
        {
            if (value.IsBsonNull) return 0.0;
            if (value.IsDouble) return value.AsDouble;
            if (value.IsInt32) return (double)value.AsInt32;
            if (value.IsInt64) return (double)value.AsInt64;
            if (value.IsDecimal128) return (double)value.AsDecimal128;
            return 0.0;
        }

        public async Task<List<ChannelEngagementKpi>> GetTopChannelsByEngagementAsync()
        {
            try
            {
                var pipeline = new[]
                {
                    new BsonDocument("$group", new BsonDocument
                    {
                        {"_id", "$channel_id"},
                        {"total_messages", new BsonDocument("$sum", 1)},
                        {"unique_users", new BsonDocument("$addToSet", "$username")},
                        {"avg_viewers", new BsonDocument("$avg", "$viewer_count")}
                    }),
                    new BsonDocument("$addFields", new BsonDocument
                    {
                        {"unique_users_count", new BsonDocument("$size", "$unique_users")}
                    }),
                    new BsonDocument("$project", new BsonDocument
                    {
                        {"channel_id", "$_id"},
                        {"total_messages", 1},
                        {"unique_users_count", 1},
                        {"avg_viewers", new BsonDocument("$round", new BsonArray {"$avg_viewers", 0})},
                        {"_id", 0}
                    }),
                    new BsonDocument("$sort", new BsonDocument("total_messages", -1)),
                    new BsonDocument("$limit", 10)
                };

                var collection = _mongoDbService.GetCollection("chat_messages");
                var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();

                return results.Select(doc => new ChannelEngagementKpi
                {
                    ChannelId = doc.Contains("channel_id") ? doc["channel_id"].AsString : "Unknown",
                    TotalMessages = SafeToInt32(doc.GetValue("total_messages", 0)),
                    UniqueUsersCount = SafeToInt32(doc.GetValue("unique_users_count", 0)),
                    AvgViewers = SafeToInt32(doc.GetValue("avg_viewers", 0)),
                    EngagementRate = CalculateEngagementRate(
                        SafeToInt32(doc.GetValue("unique_users_count", 0)),
                        SafeToInt32(doc.GetValue("avg_viewers", 1)))
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetTopChannelsByEngagementAsync: {ex.Message}");
                return new List<ChannelEngagementKpi>();
            }
        }

        public async Task<List<HourlyActivityKpi>> GetHourlyActivityAsync()
        {
            try
            {
                var pipeline = new[]
                {
                    new BsonDocument("$addFields", new BsonDocument
                    {
                        {"hour", new BsonDocument("$hour", new BsonDocument("$dateFromString", new BsonDocument
                        {
                            {"dateString", "$timestamp"},
                            {"format", "%Y-%m-%d %H:%M:%S"}
                        }))}
                    }),
                    new BsonDocument("$group", new BsonDocument
                    {
                        {"_id", "$hour"},
                        {"message_count", new BsonDocument("$sum", 1)},
                        {"avg_viewers", new BsonDocument("$avg", "$viewer_count")},
                        {"unique_channels", new BsonDocument("$addToSet", "$channel_id")}
                    }),
                    new BsonDocument("$addFields", new BsonDocument
                    {
                        {"channel_count", new BsonDocument("$size", "$unique_channels")}
                    }),
                    new BsonDocument("$project", new BsonDocument
                    {
                        {"hour", "$_id"},
                        {"message_count", 1},
                        {"avg_viewers", new BsonDocument("$round", new BsonArray {"$avg_viewers", 0})},
                        {"channel_count", 1},
                        {"_id", 0}
                    }),
                    new BsonDocument("$sort", new BsonDocument("hour", 1))
                };

                var collection = _mongoDbService.GetCollection("chat_messages");
                var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();

                return results.Select(doc => new HourlyActivityKpi
                {
                    Hour = SafeToInt32(doc.GetValue("hour", 0)),
                    MessageCount = SafeToInt32(doc.GetValue("message_count", 0)),
                    AvgViewers = SafeToInt32(doc.GetValue("avg_viewers", 0)),
                    ChannelCount = SafeToInt32(doc.GetValue("channel_count", 0))
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetHourlyActivityAsync: {ex.Message}");
                return new List<HourlyActivityKpi>();
            }
        }

        public async Task<List<CommandUsageKpi>> GetTopCommandsAsync()
        {
            try
            {
                var pipeline = new[]
                {
                    new BsonDocument("$group", new BsonDocument
                    {
                        {"_id", "$command_name"},
                        {"usage_count", new BsonDocument("$sum", 1)},
                        {"success_rate", new BsonDocument("$avg", new BsonDocument("$cond", new BsonArray
                        {
                            new BsonDocument("$eq", new BsonArray {"$success", true}),
                            1,
                            0
                        }))},
                        {"avg_response_time", new BsonDocument("$avg", "$response_time_ms")},
                        {"unique_users", new BsonDocument("$addToSet", "$username")}
                    }),
                    new BsonDocument("$addFields", new BsonDocument
                    {
                        {"user_count", new BsonDocument("$size", "$unique_users")}
                    }),
                    new BsonDocument("$project", new BsonDocument
                    {
                        {"command", "$_id"},
                        {"usage_count", 1},
                        {"success_rate", new BsonDocument("$round", new BsonArray
                        {
                            new BsonDocument("$multiply", new BsonArray {"$success_rate", 100}),
                            1
                        })},
                        {"avg_response_time", new BsonDocument("$round", new BsonArray {"$avg_response_time", 0})},
                        {"user_count", 1},
                        {"_id", 0}
                    }),
                    new BsonDocument("$sort", new BsonDocument("usage_count", -1)),
                    new BsonDocument("$limit", 15)
                };

                var collection = _mongoDbService.GetCollection("bot_commands");
                var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();

                return results.Select(doc => new CommandUsageKpi
                {
                    Command = doc.Contains("command") ? doc["command"].AsString : "Unknown",
                    UsageCount = SafeToInt32(doc.GetValue("usage_count", 0)),
                    SuccessRate = Math.Round(SafeToDouble(doc.GetValue("success_rate", 0)), 1),
                    AvgResponseTime = SafeToInt32(doc.GetValue("avg_response_time", 0)),
                    UserCount = SafeToInt32(doc.GetValue("user_count", 0))
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetTopCommandsAsync: {ex.Message}");
                return new List<CommandUsageKpi>();
            }
        }

        // Method to test MongoDB connection and data
        public async Task<Dictionary<string, object>> GetConnectionStatusAsync()
        {
            var status = new Dictionary<string, object>();

            try
            {
                // Test chat_messages collection
                var chatCollection = _mongoDbService.GetCollection("chat_messages");
                var chatCount = await chatCollection.CountDocumentsAsync(new BsonDocument());
                status["chat_messages_count"] = chatCount;

                // Test bot_commands collection  
                var commandsCollection = _mongoDbService.GetCollection("bot_commands");
                var commandsCount = await commandsCollection.CountDocumentsAsync(new BsonDocument());
                status["bot_commands_count"] = commandsCount;

                // Test sample document structure
                var sampleChat = await chatCollection.Find(new BsonDocument()).FirstOrDefaultAsync();
                if (sampleChat != null)
                {
                    status["sample_chat_fields"] = sampleChat.Names.ToList();
                }

                var sampleCommand = await commandsCollection.Find(new BsonDocument()).FirstOrDefaultAsync();
                if (sampleCommand != null)
                {
                    status["sample_command_fields"] = sampleCommand.Names.ToList();
                }

                status["connection_success"] = true;
            }
            catch (Exception ex)
            {
                status["connection_success"] = false;
                status["error"] = ex.Message;
            }

            return status;
        }

        public async Task<List<UserSearchResult>> SearchUsersAsync(string searchTerm)
        {
            try
            {
                var filter = new BsonDocument("username", new BsonDocument("$regex", new BsonDocument
        {
            { "$regex", searchTerm },
            { "$options", "i" }
        }));

                var collection = _mongoDbService.GetCollection("user_activity");
                var results = await collection.Find(filter).Limit(20).ToListAsync();

                return results.Select(doc => new UserSearchResult
                {
                    Username = doc.GetValue("username", "").AsString,
                    ChannelId = doc.GetValue("channel_id", "").AsString,
                    TotalMessages = SafeToInt32(doc.GetValue("total_messages", 0)),
                    IsSubscriber = doc.GetValue("is_subscriber", false).AsBoolean,
                    IsModerator = doc.GetValue("is_moderator", false).AsBoolean
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SearchUsersAsync: {ex.Message}");
                return new List<UserSearchResult>();
            }
        }

        public async Task<UserDetailKpi?> GetUserDetailAsync(string username)
        {
            try
            {
                var filter = new BsonDocument("username", username);
                var collection = _mongoDbService.GetCollection("user_activity");
                var result = await collection.Find(filter).FirstOrDefaultAsync();

                if (result == null) return null;

                var daysActive = CalculateDaysActive(
                    result.GetValue("first_seen", "").AsString,
                    result.GetValue("last_seen", "").AsString
                );

                var totalMessages = SafeToInt32(result.GetValue("total_messages", 0));
                var messagesPerDay = daysActive > 0 ? (double)totalMessages / daysActive : totalMessages;

                return new UserDetailKpi
                {
                    Username = result.GetValue("username", "").AsString,
                    ChannelId = result.GetValue("channel_id", "").AsString,
                    TotalMessages = totalMessages,
                    DaysActive = Math.Round(daysActive, 1),
                    MessagesPerDay = Math.Round(messagesPerDay, 1),
                    IsSubscriber = result.GetValue("is_subscriber", false).AsBoolean,
                    IsModerator = result.GetValue("is_moderator", false).AsBoolean,
                    EngagementLevel = GetEngagementLevel(messagesPerDay)
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetUserDetailAsync: {ex.Message}");
                return null;
            }
        }

        private double CalculateDaysActive(string firstSeen, string lastSeen)
        {
            if (string.IsNullOrEmpty(firstSeen) || string.IsNullOrEmpty(lastSeen))
                return 0;

            if (DateTime.TryParse(firstSeen, out var first) && DateTime.TryParse(lastSeen, out var last))
            {
                return (last - first).TotalDays;
            }
            return 0;
        }

        private string GetEngagementLevel(double messagesPerDay)
        {
            if (messagesPerDay >= 20) return "High";
            if (messagesPerDay >= 10) return "Medium";
            if (messagesPerDay >= 5) return "Low";
            return "Very Low";
        }

        private double CalculateEngagementRate(int uniqueUsers, int avgViewers)
        {
            if (avgViewers == 0) return 0.0;
            return Math.Round((double)uniqueUsers / avgViewers * 100, 2);
        }

        // Agregar estos métodos a la clase KpiService

        public async Task<ChannelDetailKpi?> GetChannelDetailAsync(string channelId)
        {
            try
            {
                var pipeline = new[]
                {
            new BsonDocument("$match", new BsonDocument("channel_id", channelId)),
            new BsonDocument("$group", new BsonDocument
            {
                {"_id", "$channel_id"},
                {"total_messages", new BsonDocument("$sum", 1)},
                {"unique_users", new BsonDocument("$addToSet", "$username")},
                {"avg_viewers", new BsonDocument("$avg", "$viewer_count")},
                {"peak_viewers", new BsonDocument("$max", "$viewer_count")},
                {"total_emotes", new BsonDocument("$sum", "$emotes_used")},
                {"subscribers", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray
                {
                    new BsonDocument("$eq", new BsonArray {"$user_type", "subscriber"}),
                    1, 0
                }))},
                {"moderators", new BsonDocument("$sum", new BsonDocument("$cond", new BsonArray
                {
                    new BsonDocument("$eq", new BsonArray {"$user_type", "moderator"}),
                    1, 0
                }))}
            }),
            new BsonDocument("$addFields", new BsonDocument
            {
                {"unique_users_count", new BsonDocument("$size", "$unique_users")},
                {"subscriber_rate", new BsonDocument("$round", new BsonArray
                {
                    new BsonDocument("$multiply", new BsonArray
                    {
                        new BsonDocument("$divide", new BsonArray {"$subscribers", new BsonDocument("$size", "$unique_users")}),
                        100
                    }),
                    1
                })}
            })
        };

                var collection = _mongoDbService.GetCollection("chat_messages");
                var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();
                var result = results.FirstOrDefault();

                if (result == null) return null;

                return new ChannelDetailKpi
                {
                    ChannelId = channelId,
                    TotalMessages = SafeToInt32(result.GetValue("total_messages", 0)),
                    UniqueUsersCount = SafeToInt32(result.GetValue("unique_users_count", 0)),
                    AvgViewers = SafeToInt32(result.GetValue("avg_viewers", 0)),
                    PeakViewers = SafeToInt32(result.GetValue("peak_viewers", 0)),
                    TotalEmotes = SafeToInt32(result.GetValue("total_emotes", 0)),
                    SubscriberCount = SafeToInt32(result.GetValue("subscribers", 0)),
                    ModeratorCount = SafeToInt32(result.GetValue("moderators", 0)),
                    SubscriberRate = SafeToDouble(result.GetValue("subscriber_rate", 0))
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetChannelDetailAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<List<HourlyActivityKpi>> GetChannelHourlyActivityAsync(string channelId)
        {
            try
            {
                var pipeline = new[]
                {
            new BsonDocument("$match", new BsonDocument("channel_id", channelId)),
            new BsonDocument("$addFields", new BsonDocument
            {
                {"hour", new BsonDocument("$hour", new BsonDocument("$dateFromString", new BsonDocument
                {
                    {"dateString", "$timestamp"},
                    {"format", "%Y-%m-%d %H:%M:%S"}
                }))}
            }),
            new BsonDocument("$group", new BsonDocument
            {
                {"_id", "$hour"},
                {"message_count", new BsonDocument("$sum", 1)},
                {"avg_viewers", new BsonDocument("$avg", "$viewer_count")},
                {"unique_users", new BsonDocument("$addToSet", "$username")}
            }),
            new BsonDocument("$addFields", new BsonDocument
            {
                {"user_count", new BsonDocument("$size", "$unique_users")}
            }),
            new BsonDocument("$sort", new BsonDocument("_id", 1))
        };

                var collection = _mongoDbService.GetCollection("chat_messages");
                var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();

                return results.Select(doc => new HourlyActivityKpi
                {
                    Hour = SafeToInt32(doc.GetValue("_id", 0)),
                    MessageCount = SafeToInt32(doc.GetValue("message_count", 0)),
                    AvgViewers = SafeToInt32(doc.GetValue("avg_viewers", 0)),
                    ChannelCount = SafeToInt32(doc.GetValue("user_count", 0))
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetChannelHourlyActivityAsync: {ex.Message}");
                return new List<HourlyActivityKpi>();
            }
        }

        public async Task<List<CommandUsageKpi>> GetChannelCommandsAsync(string channelId)
        {
            try
            {
                var pipeline = new[]
                {
            new BsonDocument("$match", new BsonDocument("channel_id", channelId)),
            new BsonDocument("$group", new BsonDocument
            {
                {"_id", "$command_name"},
                {"usage_count", new BsonDocument("$sum", 1)},
                {"success_rate", new BsonDocument("$avg", new BsonDocument("$cond", new BsonArray
                {
                    new BsonDocument("$eq", new BsonArray {"$success", true}),
                    1, 0
                }))},
                {"avg_response_time", new BsonDocument("$avg", "$response_time_ms")},
                {"unique_users", new BsonDocument("$addToSet", "$username")}
            }),
            new BsonDocument("$sort", new BsonDocument("usage_count", -1))
        };

                var collection = _mongoDbService.GetCollection("bot_commands");
                var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();

                return results.Select(doc => new CommandUsageKpi
                {
                    Command = doc.GetValue("_id", "").AsString,
                    UsageCount = SafeToInt32(doc.GetValue("usage_count", 0)),
                    SuccessRate = Math.Round(SafeToDouble(doc.GetValue("success_rate", 0)) * 100, 1),
                    AvgResponseTime = SafeToInt32(doc.GetValue("avg_response_time", 0)),
                    UserCount = SafeToInt32(doc.GetValue("unique_users", new BsonArray()).AsBsonArray.Count)
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetChannelCommandsAsync: {ex.Message}");
                return new List<CommandUsageKpi>();
            }
        }

        private static readonly Dictionary<string, (DateTime expiry, object data)> _cache = new();
        private static readonly TimeSpan CacheExpiry = TimeSpan.FromMinutes(5);

        private T GetOrSetCache<T>(string key, Func<Task<T>> factory) where T : class
        {
            if (_cache.ContainsKey(key) && _cache[key].expiry > DateTime.Now)
            {
                return (T)_cache[key].data;
            }

            var result = factory().Result;
            _cache[key] = (DateTime.Now.Add(CacheExpiry), result);
            return result;
        }

        public async Task<CommandDetailKpi?> GetCommandDetailAsync(string commandName)
        {
            try
            {
                var pipeline = new[]
                {
            new BsonDocument("$match", new BsonDocument("command_name", commandName)),
            new BsonDocument("$group", new BsonDocument
            {
                {"_id", "$command_name"},
                {"total_usage", new BsonDocument("$sum", 1)},
                {"success_rate", new BsonDocument("$avg", new BsonDocument("$cond", new BsonArray
                {
                    new BsonDocument("$eq", new BsonArray {"$success", true}),
                    1, 0
                }))},
                {"avg_response_time", new BsonDocument("$avg", "$response_time_ms")},
                {"unique_users", new BsonDocument("$addToSet", "$username")},
                {"unique_channels", new BsonDocument("$addToSet", "$channel_id")},
                {"parameters", new BsonDocument("$push", "$parameters")},
                {"non_empty_parameters", new BsonDocument("$push", new BsonDocument("$cond", new BsonArray
                {
                    new BsonDocument("$ne", new BsonArray {"$parameters", ""}),
                    "$parameters",
                    "$$REMOVE"
                }))}
            }),
            new BsonDocument("$addFields", new BsonDocument
            {
                {"unique_users_count", new BsonDocument("$size", "$unique_users")},
                {"unique_channels_count", new BsonDocument("$size", "$unique_channels")},
                {"parameters_count", new BsonDocument("$size", "$non_empty_parameters")}
            })
        };

                var collection = _mongoDbService.GetCollection("bot_commands");
                var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();
                var result = results.FirstOrDefault();

                if (result == null) return null;

                // Find most common parameter
                var parameters = result.GetValue("non_empty_parameters", new BsonArray()).AsBsonArray;
                var mostCommonParam = parameters.GroupBy(p => p.AsString)
                                              .OrderByDescending(g => g.Count())
                                              .FirstOrDefault()?.Key ?? "";

                return new CommandDetailKpi
                {
                    CommandName = commandName,
                    TotalUsage = SafeToInt32(result.GetValue("total_usage", 0)),
                    OverallSuccessRate = Math.Round(SafeToDouble(result.GetValue("success_rate", 0)) * 100, 1),
                    AvgResponseTime = SafeToInt32(result.GetValue("avg_response_time", 0)),
                    UniqueUsers = SafeToInt32(result.GetValue("unique_users_count", 0)),
                    UniqueChannels = SafeToInt32(result.GetValue("unique_channels_count", 0)),
                    TotalParameters = SafeToInt32(result.GetValue("parameters_count", 0)),
                    MostCommonParameter = mostCommonParam
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetCommandDetailAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<List<CommandPerformanceKpi>> GetCommandPerformanceAsync(string commandName)
        {
            try
            {
                var pipeline = new[]
                {
            new BsonDocument("$match", new BsonDocument("command_name", commandName)),
            new BsonDocument("$addFields", new BsonDocument
            {
                {"hour", new BsonDocument("$hour", new BsonDocument("$dateFromString", new BsonDocument
                {
                    {"dateString", "$timestamp"},
                    {"format", "%Y-%m-%d %H:%M:%S"}
                }))}
            }),
            new BsonDocument("$group", new BsonDocument
            {
                {"_id", "$hour"},
                {"usage_count", new BsonDocument("$sum", 1)},
                {"success_rate", new BsonDocument("$avg", new BsonDocument("$cond", new BsonArray
                {
                    new BsonDocument("$eq", new BsonArray {"$success", true}),
                    1, 0
                }))},
                {"avg_response_time", new BsonDocument("$avg", "$response_time_ms")}
            }),
            new BsonDocument("$sort", new BsonDocument("_id", 1))
        };

                var collection = _mongoDbService.GetCollection("bot_commands");
                var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();

                return results.Select(doc => new CommandPerformanceKpi
                {
                    Hour = SafeToInt32(doc.GetValue("_id", 0)),
                    UsageCount = SafeToInt32(doc.GetValue("usage_count", 0)),
                    SuccessRate = Math.Round(SafeToDouble(doc.GetValue("success_rate", 0)) * 100, 1),
                    AvgResponseTime = SafeToInt32(doc.GetValue("avg_response_time", 0))
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetCommandPerformanceAsync: {ex.Message}");
                return new List<CommandPerformanceKpi>();
            }
        }

        public async Task<List<CommandChannelKpi>> GetCommandChannelsAsync(string commandName)
        {
            try
            {
                var pipeline = new[]
                {
            new BsonDocument("$match", new BsonDocument("command_name", commandName)),
            new BsonDocument("$group", new BsonDocument
            {
                {"_id", "$channel_id"},
                {"usage_count", new BsonDocument("$sum", 1)},
                {"success_rate", new BsonDocument("$avg", new BsonDocument("$cond", new BsonArray
                {
                    new BsonDocument("$eq", new BsonArray {"$success", true}),
                    1, 0
                }))},
                {"avg_response_time", new BsonDocument("$avg", "$response_time_ms")}
            }),
            new BsonDocument("$sort", new BsonDocument("usage_count", -1)),
            new BsonDocument("$limit", 10)
        };

                var collection = _mongoDbService.GetCollection("bot_commands");
                var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();

                return results.Select(doc => new CommandChannelKpi
                {
                    ChannelId = doc.GetValue("_id", "").AsString,
                    UsageCount = SafeToInt32(doc.GetValue("usage_count", 0)),
                    SuccessRate = Math.Round(SafeToDouble(doc.GetValue("success_rate", 0)) * 100, 1),
                    AvgResponseTime = SafeToInt32(doc.GetValue("avg_response_time", 0))
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetCommandChannelsAsync: {ex.Message}");
                return new List<CommandChannelKpi>();
            }
        }

        public async Task<List<GamePopularityKpi>> GetGamePopularityAsync()
        {
            try
            {
                var pipeline = new[]
                {
            new BsonDocument("$group", new BsonDocument
            {
                {"_id", "$game_category"},
                {"total_streams", new BsonDocument("$sum", 1)},
                {"total_viewers", new BsonDocument("$sum", "$peak_viewers")},
                {"avg_duration", new BsonDocument("$avg", new BsonDocument("$divide", new BsonArray
                {
                    new BsonDocument("$subtract", new BsonArray
                    {
                        new BsonDocument("$dateFromString", new BsonDocument
                        {
                            {"dateString", "$end_time"},
                            {"format", "%Y-%m-%d %H:%M:%S"}
                        }),
                        new BsonDocument("$dateFromString", new BsonDocument
                        {
                            {"dateString", "$start_time"},
                            {"format", "%Y-%m-%d %H:%M:%S"}
                        })
                    }),
                    3600000
                }))},
                {"avg_peak_viewers", new BsonDocument("$avg", "$peak_viewers")}
            }),
            new BsonDocument("$project", new BsonDocument
            {
                {"game", "$_id"},
                {"total_streams", 1},
                {"total_viewers", 1},
                {"avg_duration_hours", new BsonDocument("$round", new BsonArray {"$avg_duration", 1})},
                {"avg_peak_viewers", new BsonDocument("$round", new BsonArray {"$avg_peak_viewers", 0})},
                {"_id", 0}
            }),
            new BsonDocument("$sort", new BsonDocument("total_streams", -1))
        };

                var collection = _mongoDbService.GetCollection("stream_sessions");
                var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();

                return results.Select(doc => new GamePopularityKpi
                {
                    Game = doc.GetValue("game", "").AsString,
                    TotalStreams = SafeToInt32(doc.GetValue("total_streams", 0)),
                    TotalViewers = SafeToInt32(doc.GetValue("total_viewers", 0)),
                    AvgDurationHours = SafeToDouble(doc.GetValue("avg_duration_hours", 0)),
                    AvgPeakViewers = SafeToInt32(doc.GetValue("avg_peak_viewers", 0))
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetGamePopularityAsync: {ex.Message}");
                return new List<GamePopularityKpi>();
            }
        }

        public async Task<GameDetailKpi?> GetGameDetailAsync(string gameCategory)
        {
            try
            {
                var pipeline = new[]
                {
            new BsonDocument("$match", new BsonDocument("game_category", gameCategory)),
            new BsonDocument("$group", new BsonDocument
            {
                {"_id", "$game_category"},
                {"total_streams", new BsonDocument("$sum", 1)},
                {"total_viewers", new BsonDocument("$sum", "$peak_viewers")},
                {"avg_duration", new BsonDocument("$avg", new BsonDocument("$divide", new BsonArray
                {
                    new BsonDocument("$subtract", new BsonArray
                    {
                        new BsonDocument("$dateFromString", new BsonDocument
                        {
                            {"dateString", "$end_time"},
                            {"format", "%Y-%m-%d %H:%M:%S"}
                        }),
                        new BsonDocument("$dateFromString", new BsonDocument
                        {
                            {"dateString", "$start_time"},
                            {"format", "%Y-%m-%d %H:%M:%S"}
                        })
                    }),
                    3600000
                }))},
                {"avg_peak_viewers", new BsonDocument("$avg", "$peak_viewers")},
                {"total_messages", new BsonDocument("$sum", "$total_messages")},
                {"unique_streamers", new BsonDocument("$addToSet", "$channel_id")}
            }),
            new BsonDocument("$addFields", new BsonDocument
            {
                {"unique_streamers_count", new BsonDocument("$size", "$unique_streamers")},
                {"engagement_rate", new BsonDocument("$round", new BsonArray
                {
                    new BsonDocument("$divide", new BsonArray {"$total_messages", "$total_viewers"}),
                    2
                })}
            })
        };

                var collection = _mongoDbService.GetCollection("stream_sessions");
                var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();
                var result = results.FirstOrDefault();

                if (result == null) return null;

                return new GameDetailKpi
                {
                    GameCategory = gameCategory,
                    TotalStreams = SafeToInt32(result.GetValue("total_streams", 0)),
                    TotalViewers = SafeToInt32(result.GetValue("total_viewers", 0)),
                    AvgStreamDuration = SafeToDouble(result.GetValue("avg_duration", 0)),
                    AvgPeakViewers = SafeToInt32(result.GetValue("avg_peak_viewers", 0)),
                    TotalMessages = SafeToInt32(result.GetValue("total_messages", 0)),
                    UniqueStreamers = SafeToInt32(result.GetValue("unique_streamers_count", 0)),
                    EngagementRate = SafeToDouble(result.GetValue("engagement_rate", 0))
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetGameDetailAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<List<GameStreamKpi>> GetGameStreamsAsync(string gameCategory)
        {
            try
            {
                var pipeline = new[]
                {
            new BsonDocument("$match", new BsonDocument("game_category", gameCategory)),
            new BsonDocument("$group", new BsonDocument
            {
                {"_id", "$channel_id"},
                {"stream_count", new BsonDocument("$sum", 1)},
                {"avg_duration", new BsonDocument("$avg", new BsonDocument("$divide", new BsonArray
                {
                    new BsonDocument("$subtract", new BsonArray
                    {
                        new BsonDocument("$dateFromString", new BsonDocument
                        {
                            {"dateString", "$end_time"},
                            {"format", "%Y-%m-%d %H:%M:%S"}
                        }),
                        new BsonDocument("$dateFromString", new BsonDocument
                        {
                            {"dateString", "$start_time"},
                            {"format", "%Y-%m-%d %H:%M:%S"}
                        })
                    }),
                    3600000
                }))},
                {"avg_viewers", new BsonDocument("$avg", "$peak_viewers")},
                {"total_messages", new BsonDocument("$sum", "$total_messages")}
            }),
            new BsonDocument("$sort", new BsonDocument("stream_count", -1)),
            new BsonDocument("$limit", 10)
        };

                var collection = _mongoDbService.GetCollection("stream_sessions");
                var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();

                return results.Select(doc => new GameStreamKpi
                {
                    ChannelId = doc.GetValue("_id", "").AsString,
                    StreamCount = SafeToInt32(doc.GetValue("stream_count", 0)),
                    AvgDuration = Math.Round(SafeToDouble(doc.GetValue("avg_duration", 0)), 1),
                    AvgViewers = SafeToInt32(doc.GetValue("avg_viewers", 0)),
                    TotalMessages = SafeToInt32(doc.GetValue("total_messages", 0))
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetGameStreamsAsync: {ex.Message}");
                return new List<GameStreamKpi>();
            }
        }

        public async Task<List<GameEngagementKpi>> GetGameEngagementAsync(string gameCategory)
        {
            try
            {
                var pipeline = new[]
                {
            new BsonDocument("$match", new BsonDocument("game_category", gameCategory)),
            new BsonDocument("$addFields", new BsonDocument
            {
                {"hour", new BsonDocument("$hour", new BsonDocument("$dateFromString", new BsonDocument
                {
                    {"dateString", "$start_time"},
                    {"format", "%Y-%m-%d %H:%M:%S"}
                }))}
            }),
            new BsonDocument("$group", new BsonDocument
            {
                {"_id", "$hour"},
                {"stream_count", new BsonDocument("$sum", 1)},
                {"avg_viewers", new BsonDocument("$avg", "$peak_viewers")},
                {"message_count", new BsonDocument("$sum", "$total_messages")}
            }),
            new BsonDocument("$sort", new BsonDocument("_id", 1))
        };

                var collection = _mongoDbService.GetCollection("stream_sessions");
                var results = await collection.Aggregate<BsonDocument>(pipeline).ToListAsync();

                return results.Select(doc => new GameEngagementKpi
                {
                    Hour = SafeToInt32(doc.GetValue("_id", 0)),
                    StreamCount = SafeToInt32(doc.GetValue("stream_count", 0)),
                    AvgViewers = SafeToInt32(doc.GetValue("avg_viewers", 0)),
                    MessageCount = SafeToInt32(doc.GetValue("message_count", 0))
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetGameEngagementAsync: {ex.Message}");
                return new List<GameEngagementKpi>();
            }
        }

        public async Task<string> ExportToCsvAsync(string reportType)
        {
            var csv = new StringBuilder();

            try
            {
                switch (reportType?.ToLower())
                {
                    case "channels":
                        var channels = await GetTopChannelsByEngagementAsync();
                        csv.AppendLine("Channel,Total Messages,Unique Users,Avg Viewers,Engagement Rate");
                        foreach (var channel in channels)
                        {
                            csv.AppendLine($"\"{channel.ChannelId}\",{channel.TotalMessages},{channel.UniqueUsersCount},{channel.AvgViewers},{channel.EngagementRate}");
                        }
                        break;

                    case "commands":
                        var commands = await GetTopCommandsAsync();
                        csv.AppendLine("Command,Usage Count,Success Rate,Avg Response Time,User Count");
                        foreach (var command in commands)
                        {
                            csv.AppendLine($"\"{command.Command}\",{command.UsageCount},{command.SuccessRate},{command.AvgResponseTime},{command.UserCount}");
                        }
                        break;

                    case "overview":
                        var overviewChannels = await GetTopChannelsByEngagementAsync();
                        var overviewCommands = await GetTopCommandsAsync();
                        csv.AppendLine("Metric,Value");
                        csv.AppendLine($"Total Channels,{overviewChannels.Count}");
                        csv.AppendLine($"Total Messages,{overviewChannels.Sum(c => c.TotalMessages)}");
                        csv.AppendLine($"Total Users,{overviewChannels.Sum(c => c.UniqueUsersCount)}");
                        csv.AppendLine($"Total Commands,{overviewCommands.Sum(c => c.UsageCount)}");
                        csv.AppendLine($"Generated At,{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                        break;

                    case "users":
                        csv.AppendLine("Message: User reports not yet implemented in CSV export");
                        break;

                    case "games":
                        var games = await GetGamePopularityAsync();
                        csv.AppendLine("Game,Total Streams,Total Viewers,Avg Duration Hours,Avg Peak Viewers");
                        foreach (var game in games)
                        {
                            csv.AppendLine($"\"{game.Game}\",{game.TotalStreams},{game.TotalViewers},{game.AvgDurationHours},{game.AvgPeakViewers}");
                        }
                        break;

                    default:
                        csv.AppendLine("Error: Invalid report type specified");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ExportToCsvAsync: {ex.Message}");
                csv.Clear();
                csv.AppendLine($"Error generating CSV: {ex.Message}");
                csv.AppendLine($"Report Type: {reportType}");
                csv.AppendLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            }

            return csv.ToString();
        }
    }
}