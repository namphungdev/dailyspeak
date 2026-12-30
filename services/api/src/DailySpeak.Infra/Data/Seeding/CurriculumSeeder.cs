using DailySpeak.Infra.Entities;
using Microsoft.EntityFrameworkCore;

namespace DailySpeak.Infra.Data.Seeding;

public static class CurriculumSeeder
{
    private sealed record LessonSeed(
        string Slug,
        string TitleTarget,
        string TitleNative,
        string DescriptionTarget,
        string DescriptionNative,
        string ScenarioTarget,
        string ScenarioNative,
        string CategoryTag,
        int EstimatedMinutes,
        string RoleATitleTarget,
        string RoleATitleNative,
        string RoleADescTarget,
        string RoleADescNative,
        string RoleBTitleTarget,
        string RoleBTitleNative,
        string RoleBDescTarget,
        string RoleBDescNative);

    private sealed record TopicSeed(
        string Slug,
        string TitleTarget,
        string TitleNative,
        string DescriptionTarget,
        string DescriptionNative,
        string ProficiencyLevel,
        int SortOrder,
        IReadOnlyList<LessonSeed> Lessons);

    public static async Task SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
    {
        var existingTopicSlugs = await dbContext.SpeakingTopics
            .Select(t => t.Slug)
            .ToHashSetAsync(cancellationToken);

        var existingLessonSlugs = await dbContext.SpeakingLessons
            .Select(l => l.LessonSlug)
            .ToHashSetAsync(cancellationToken);

        var topics = BuildTopicSeeds();
        var hasChanges = false;

        foreach (var topicSeed in topics)
        {
            SpeakingTopicEntity topicEntity;
            if (!existingTopicSlugs.Contains(topicSeed.Slug))
            {
                topicEntity = new SpeakingTopicEntity
                {
                    Id = Guid.NewGuid(),
                    Slug = topicSeed.Slug,
                    TargetLanguageCode = "en",
                    NativeLanguageCode = "vi",
                    SpeechLocale = "en-US",
                    TitleTarget = topicSeed.TitleTarget,
                    TitleNative = topicSeed.TitleNative,
                    DescriptionTarget = topicSeed.DescriptionTarget,
                    DescriptionNative = topicSeed.DescriptionNative,
                    ProficiencyLevel = topicSeed.ProficiencyLevel,
                    Track = "Lessons",
                    SortOrder = topicSeed.SortOrder,
                    IsPublished = true
                };
                dbContext.SpeakingTopics.Add(topicEntity);
                hasChanges = true;
            }
            else
            {
                topicEntity = await dbContext.SpeakingTopics
                    .FirstAsync(t => t.Slug == topicSeed.Slug, cancellationToken);
            }

            for (var i = 0; i < topicSeed.Lessons.Count; i++)
            {
                var lessonSeed = topicSeed.Lessons[i];
                if (existingLessonSlugs.Contains(lessonSeed.Slug))
                {
                    continue;
                }

                var lessonId = Guid.NewGuid();
                var roleAId = Guid.NewGuid();
                var roleBId = Guid.NewGuid();

                var lesson = new SpeakingLessonEntity
                {
                    Id = lessonId,
                    TopicId = topicEntity.Id,
                    LessonSlug = lessonSeed.Slug,
                    TitleTarget = lessonSeed.TitleTarget,
                    TitleNative = lessonSeed.TitleNative,
                    DescriptionTarget = lessonSeed.DescriptionTarget,
                    DescriptionNative = lessonSeed.DescriptionNative,
                    ScenarioTarget = lessonSeed.ScenarioTarget,
                    ScenarioNative = lessonSeed.ScenarioNative,
                    CategoryTag = lessonSeed.CategoryTag,
                    SortOrder = i + 1,
                    EstimatedMinutes = lessonSeed.EstimatedMinutes,
                    IsPublished = true,
                    Roles =
                    [
                        new SpeakingLessonRoleEntity
                        {
                            Id = roleAId,
                            LessonId = lessonId,
                            RoleCode = "a",
                            SortOrder = 1,
                            TitleTarget = lessonSeed.RoleATitleTarget,
                            TitleNative = lessonSeed.RoleATitleNative,
                            DescriptionTarget = lessonSeed.RoleADescTarget,
                            DescriptionNative = lessonSeed.RoleADescNative
                        },
                        new SpeakingLessonRoleEntity
                        {
                            Id = roleBId,
                            LessonId = lessonId,
                            RoleCode = "b",
                            SortOrder = 2,
                            TitleTarget = lessonSeed.RoleBTitleTarget,
                            TitleNative = lessonSeed.RoleBTitleNative,
                            DescriptionTarget = lessonSeed.RoleBDescTarget,
                            DescriptionNative = lessonSeed.RoleBDescNative
                        }
                    ],
                    Goals =
                    [
                        new SpeakingLessonGoalEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            SortOrder = 1,
                            TextTarget = $"Start the {lessonSeed.TitleTarget.ToLowerInvariant()} exchange politely.",
                            TextNative = $"Mở đầu cuộc hội thoại về {lessonSeed.TitleNative.ToLowerInvariant()} một cách lịch sự."
                        },
                        new SpeakingLessonGoalEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            SortOrder = 2,
                            TextTarget = "Ask and answer key follow-up questions clearly.",
                            TextNative = "Đặt và trả lời các câu hỏi tiếp theo một cách rõ ràng."
                        },
                        new SpeakingLessonGoalEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            SortOrder = 3,
                            TextTarget = "Confirm details and close the interaction naturally.",
                            TextNative = "Xác nhận thông tin và kết thúc cuộc trò chuyện tự nhiên."
                        }
                    ],
                    KeyPatterns =
                    [
                        new SpeakingLessonKeyPatternEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            SortOrder = 1,
                            PhraseTarget = "Could you help me with this, please?",
                            PhoneticText = null,
                            MeaningNative = "Bạn có thể giúp tôi việc này được không?"
                        },
                        new SpeakingLessonKeyPatternEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            SortOrder = 2,
                            PhraseTarget = "I would like to check the details first.",
                            PhoneticText = null,
                            MeaningNative = "Tôi muốn kiểm tra thông tin chi tiết trước."
                        },
                        new SpeakingLessonKeyPatternEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            SortOrder = 3,
                            PhraseTarget = "Thank you, that works great for me.",
                            PhoneticText = null,
                            MeaningNative = "Cảm ơn bạn, như vậy rất phù hợp với tôi."
                        }
                    ],
                    Turns =
                    [
                        new SpeakingLessonTurnEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            RoleId = roleAId,
                            TurnOrder = 1,
                            TextTarget = $"Hi there! I'm ready to get started with {lessonSeed.TitleTarget.ToLowerInvariant()}.",
                            PhoneticText = null,
                            TextNative = $"Xin chào! Tôi đã sẵn sàng bắt đầu phần {lessonSeed.TitleNative.ToLowerInvariant()}."
                        },
                        new SpeakingLessonTurnEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            RoleId = roleBId,
                            TurnOrder = 2,
                            TextTarget = "Welcome! Let me know what you need today.",
                            PhoneticText = null,
                            TextNative = "Chào mừng bạn! Hãy cho tôi biết bạn cần gì hôm nay."
                        },
                        new SpeakingLessonTurnEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            RoleId = roleAId,
                            TurnOrder = 3,
                            TextTarget = "Could you share the available options with me?",
                            PhoneticText = null,
                            TextNative = "Bạn có thể chia sẻ các lựa chọn hiện có giúp tôi không?"
                        },
                        new SpeakingLessonTurnEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            RoleId = roleBId,
                            TurnOrder = 4,
                            TextTarget = "Of course. Here are the most popular choices right now.",
                            PhoneticText = null,
                            TextNative = "Tất nhiên rồi. Đây là những lựa chọn phổ biến nhất hiện nay."
                        },
                        new SpeakingLessonTurnEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            RoleId = roleAId,
                            TurnOrder = 5,
                            TextTarget = "That sounds great. Let's go with the first option.",
                            PhoneticText = null,
                            TextNative = "Nghe tuyệt đấy. Hãy chọn phương án đầu tiên nhé."
                        },
                        new SpeakingLessonTurnEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            RoleId = roleBId,
                            TurnOrder = 6,
                            TextTarget = "All set! Have a wonderful rest of your day.",
                            PhoneticText = null,
                            TextNative = "Xong rồi nhé! Chúc bạn có một ngày thật tuyệt vời."
                        }
                    ],
                    Scenarios =
                    [
                        new SpeakingLessonScenarioEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            VariationCode = "v1",
                            SortOrder = 1,
                            TitleTarget = "Standard Situation",
                            TitleNative = "Tình huống tiêu chuẩn",
                            DescriptionTarget = $"Practice {lessonSeed.TitleTarget.ToLowerInvariant()} in a calm, friendly setting.",
                            DescriptionNative = $"Thực hành {lessonSeed.TitleNative.ToLowerInvariant()} trong bối cảnh thân thiện, bình tĩnh.",
                            SystemPromptContext = $"You are practicing '{lessonSeed.TitleTarget}' ({lessonSeed.ScenarioTarget}) in a standard friendly setting."
                        },
                        new SpeakingLessonScenarioEntity
                        {
                            Id = Guid.NewGuid(),
                            LessonId = lessonId,
                            VariationCode = "v2",
                            SortOrder = 2,
                            TitleTarget = "Quick Change Request",
                            TitleNative = "Yêu cầu thay đổi nhanh",
                            DescriptionTarget = $"Handle a small unexpected change during {lessonSeed.TitleTarget.ToLowerInvariant()}.",
                            DescriptionNative = $"Xử lý một thay đổi nhỏ bất ngờ trong tình huống {lessonSeed.TitleNative.ToLowerInvariant()}.",
                            SystemPromptContext = $"You are practicing '{lessonSeed.TitleTarget}' where a small schedule or preference change occurs."
                        }
                    ]
                };

                dbContext.SpeakingLessons.Add(lesson);
                hasChanges = true;
            }
        }

        var hasSharedRepairPhrases = await dbContext.SpeakingLessonRepairPhrases
            .AnyAsync(
                r => r.LessonId == null && r.TargetLanguageCode == "en" && r.NativeLanguageCode == "vi",
                cancellationToken);

        if (!hasSharedRepairPhrases)
        {
            dbContext.SpeakingLessonRepairPhrases.AddRange(
                new SpeakingLessonRepairPhraseEntity
                {
                    Id = Guid.NewGuid(),
                    LessonId = null,
                    TargetLanguageCode = "en",
                    NativeLanguageCode = "vi",
                    SortOrder = 1,
                    PhraseTarget = "Could you say that again more slowly, please?",
                    PhoneticText = null,
                    MeaningNative = "Bạn có thể nói lại chậm hơn một chút được không?"
                },
                new SpeakingLessonRepairPhraseEntity
                {
                    Id = Guid.NewGuid(),
                    LessonId = null,
                    TargetLanguageCode = "en",
                    NativeLanguageCode = "vi",
                    SortOrder = 2,
                    PhraseTarget = "Sorry, I didn't catch the last part.",
                    PhoneticText = null,
                    MeaningNative = "Xin lỗi, tôi chưa nghe rõ phần cuối."
                },
                new SpeakingLessonRepairPhraseEntity
                {
                    Id = Guid.NewGuid(),
                    LessonId = null,
                    TargetLanguageCode = "en",
                    NativeLanguageCode = "vi",
                    SortOrder = 3,
                    PhraseTarget = "What does that word mean in simple English?",
                    PhoneticText = null,
                    MeaningNative = "Từ đó nghĩa là gì bằng tiếng Anh đơn giản?"
                },
                new SpeakingLessonRepairPhraseEntity
                {
                    Id = Guid.NewGuid(),
                    LessonId = null,
                    TargetLanguageCode = "en",
                    NativeLanguageCode = "vi",
                    SortOrder = 4,
                    PhraseTarget = "Let me try saying that another way.",
                    PhoneticText = null,
                    MeaningNative = "Để tôi thử diễn đạt lại theo cách khác."
                });
            hasChanges = true;
        }

        if (hasChanges)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private static IReadOnlyList<TopicSeed> BuildTopicSeeds() =>
    [
        new TopicSeed(
            Slug: "daily-conversations",
            TitleTarget: "Daily Conversations",
            TitleNative: "Giao tiếp hàng ngày",
            DescriptionTarget: "Build confidence in everyday greetings, small talk, and neighborhood errands.",
            DescriptionNative: "Xây dựng sự tự tin khi chào hỏi, trò chuyện ngắn và xử lý các việc thường ngày.",
            ProficiencyLevel: "A1",
            SortOrder: 1,
            Lessons:
            [
                new LessonSeed(
                    "daily-greetings-and-introductions",
                    "Greetings & Introductions",
                    "Chào hỏi & Giới thiệu bản thân",
                    "Meet someone new and exchange names and backgrounds.",
                    "Làm quen người mới, trao đổi tên và thông tin cơ bản.",
                    "You meet a new neighbor in your apartment lobby and introduce yourself.",
                    "Bạn gặp một người hàng xóm mới tại sảnh chung cư và giới thiệu bản thân.",
                    "Everyday",
                    8,
                    "New Neighbor", "Hàng xóm mới",
                    "Initiate a friendly introduction.", "Chủ động bắt chuyện và giới thiệu.",
                    "Resident", "Cư dân",
                    "Respond warmly and ask follow-up questions.", "Phản hồi thân thiện và hỏi thăm."),
                new LessonSeed(
                    "ordering-morning-coffee",
                    "Ordering Morning Coffee",
                    "Gọi cà phê buổi sáng",
                    "Order drinks, customize milk/sugar, and pay politely.",
                    "Gọi đồ uống, tùy chỉnh sữa/đường và thanh toán lịch sự.",
                    "You are at a busy neighborhood cafe ordering your morning coffee.",
                    "Bạn đang ở một quán cà phê quen thuộc để gọi ly cà phê buổi sáng.",
                    "Cafe",
                    10,
                    "Customer", "Khách hàng",
                    "Order your drink and customize it.", "Gọi đồ uống theo sở thích.",
                    "Barista", "Nhân viên pha chế",
                    "Take the order and confirm size and extras.", "Nhận order và xác nhận kích cỡ."),
                new LessonSeed(
                    "asking-for-directions",
                    "Asking for Directions",
                    "Hỏi đường đi",
                    "Ask how to reach a nearby station or landmark.",
                    "Hỏi đường đến ga tàu hoặc địa điểm gần đó.",
                    "You are looking for the nearest metro station while walking downtown.",
                    "Bạn đang tìm trạm tàu điện gần nhất khi đi bộ ở trung tâm.",
                    "City",
                    10,
                    "Traveler", "Người hỏi đường",
                    "Ask clearly for landmarks and walking time.", "Hỏi rõ điểm mốc và thời gian đi bộ.",
                    "Local", "Người địa phương",
                    "Give simple step-by-step directions.", "Chỉ đường từng bước đơn giản."),
                new LessonSeed(
                    "grocery-store-checkout",
                    "At the Grocery Store",
                    "Mua sắm tại siêu thị",
                    "Find items on the aisle and complete checkout.",
                    "Tìm món đồ trên quầy và thanh toán tại thu ngân.",
                    "You need help finding fresh ingredients and paying at the counter.",
                    "Bạn cần tìm nguyên liệu tươi và thanh toán ở quầy thu ngân.",
                    "Shopping",
                    9,
                    "Shopper", "Người mua hàng",
                    "Ask where an item is located and pay.", "Hỏi vị trí món hàng và thanh toán.",
                    "Store Clerk", "Nhân viên cửa hàng",
                    "Guide the shopper and ask about bags.", "Hướng dẫn khách và hỏi về túi đựng."),
                new LessonSeed(
                    "making-weekend-plans",
                    "Making Weekend Plans",
                    "Lên kế hoạch cuối tuần",
                    "Suggest activities, agree on time, and confirm location.",
                    "Đề xuất hoạt động, thống nhất giờ và địa điểm gặp.",
                    "You and a friend are deciding what to do this Saturday afternoon.",
                    "Bạn và một người bạn đang bàn xem sẽ làm gì vào chiều thứ Bảy.",
                    "Social",
                    10,
                    "Friend A", "Người bạn A",
                    "Propose a movie or park walk.", "Đề xuất đi xem phim hoặc dạo công viên.",
                    "Friend B", "Người bạn B",
                    "Check your schedule and confirm a time.", "Kiểm tra lịch và chốt giờ hẹn."),
                new LessonSeed(
                    "visiting-the-pharmacy",
                    "Visiting the Pharmacy",
                    "Mua thuốc tại hiệu thuốc",
                    "Describe mild symptoms and ask for dosage advice.",
                    "Mô tả triệu chứng nhẹ và hỏi hướng dẫn sử dụng.",
                    "You have a mild sore throat and visit a local pharmacy.",
                    "Bạn bị đau họng nhẹ và ghé hiệu thuốc gần nhà.",
                    "Health",
                    12,
                    "Patient", "Khách mua thuốc",
                    "Explain symptoms and ask how to take medicine.", "Nêu triệu chứng và hỏi cách dùng.",
                    "Pharmacist", "Dược sĩ",
                    "Recommend an option and explain dosage.", "Tư vấn thuốc và hướng dẫn liều dùng.")
            ]),
        new TopicSeed(
            Slug: "travel-and-dining",
            TitleTarget: "Travel & Dining",
            TitleNative: "Du lịch & Ẩm thực",
            DescriptionTarget: "Navigate airports, hotels, and restaurants smoothly on your trips.",
            DescriptionNative: "Tự tin giao tiếp tại sân bay, khách sạn và nhà hàng trong mỗi chuyến đi.",
            ProficiencyLevel: "A1",
            SortOrder: 2,
            Lessons:
            [
                new LessonSeed(
                    "hotel-check-in",
                    "Hotel Check-In",
                    "Nhận phòng khách sạn",
                    "Confirm your reservation, breakfast hours, and Wi-Fi.",
                    "Xác nhận đặt phòng, giờ ăn sáng và mật khẩu Wi-Fi.",
                    "You arrive at your hotel after a long flight and check in at the front desk.",
                    "Bạn vừa đến khách sạn sau chuyến bay dài và làm thủ tục nhận phòng.",
                    "Hotel",
                    10,
                    "Guest", "Khách lưu trú",
                    "Provide booking name and ask about amenities.", "Cung cấp tên đặt phòng và hỏi tiện ích.",
                    "Receptionist", "Lễ tân",
                    "Verify booking and hand over the key card.", "Xác nhận phòng và giao thẻ phòng."),
                new LessonSeed(
                    "booking-a-restaurant-table",
                    "Booking a Table",
                    "Đặt bàn nhà hàng",
                    "Request a table for your group and mention seating preferences.",
                    "Đặt bàn cho nhóm và nêu yêu cầu chỗ ngồi.",
                    "You arrive at a popular restaurant for dinner without a reservation.",
                    "Bạn đến một nhà hàng đông khách vào buổi tối và muốn xin bàn.",
                    "Dining",
                    9,
                    "Diner", "Thực khách",
                    "Ask for a table for two near the window.", "Hỏi bàn cho hai người gần cửa sổ.",
                    "Host", "Nhân viên đón khách",
                    "Check availability and quote wait time.", "Kiểm tra bàn trống và báo thời gian chờ."),
                new LessonSeed(
                    "ordering-dinner-and-allergies",
                    "Ordering Dinner & Dietary Needs",
                    "Gọi món tối & Lưu ý dị ứng",
                    "Ask about ingredients, order courses, and request the bill.",
                    "Hỏi thành phần món ăn, gọi món chính và xin hóa đơn.",
                    "You are ordering dinner and want to make sure a dish has no peanuts.",
                    "Bạn đang gọi bữa tối và muốn chắc chắn món ăn không có đậu phộng.",
                    "Dining",
                    12,
                    "Diner", "Thực khách",
                    "Ask about allergens and order your meal.", "Hỏi thành phần dị ứng và gọi món.",
                    "Server", "Nhân viên phục vụ",
                    "Explain dish ingredients and take the order.", "Giải thích thành phần và ghi order."),
                new LessonSeed(
                    "airport-boarding-gate",
                    "At the Airport Gate",
                    "Tại cổng lên máy bay",
                    "Confirm boarding time, seat assignment, and carry-on rules.",
                    "Xác nhận giờ lên máy bay, số ghế và hành lý xách tay.",
                    "You check with the gate agent before boarding begins.",
                    "Bạn hỏi nhân viên tại cổng ra máy bay trước giờ lên tàu.",
                    "Travel",
                    10,
                    "Passenger", "Hành khách",
                    "Verify boarding group and gate status.", "Xác nhận nhóm lên máy bay và tình trạng cổng.",
                    "Gate Agent", "Nhân viên cổng",
                    "Check boarding pass and explain boarding order.", "Kiểm tra thẻ lên tàu và hướng dẫn."),
                new LessonSeed(
                    "taking-a-taxi-to-hotel",
                    "Taking a Taxi",
                    "Đi taxi về khách sạn",
                    "Give your destination, ask about fare, and confirm drop-off.",
                    "Nói điểm đến, hỏi giá cước và xác nhận điểm dừng.",
                    "You get into a taxi outside the airport terminal.",
                    "Bạn lên xe taxi ở ngoài sảnh sân bay.",
                    "Transport",
                    8,
                    "Passenger", "Hành khách",
                    "Share address and ask for estimated time.", "Đưa địa chỉ và hỏi thời gian dự kiến.",
                    "Driver", "Tài xế",
                    "Confirm route and payment method.", "Xác nhận lộ trình và cách thanh toán."),
                new LessonSeed(
                    "buying-train-tickets",
                    "Buying Train Tickets",
                    "Mua vé tàu hỏa",
                    "Choose departure time, round-trip options, and platform.",
                    "Chọn giờ khởi hành, vé khứ hồi và sân ga.",
                    "You are at the central train station ticket counter.",
                    "Bạn đang đứng tại quầy bán vé ở ga tàu trung tâm.",
                    "Transport",
                    10,
                    "Traveler", "Hành khách",
                    "Ask for the next direct train and ticket price.", "Hỏi chuyến tàu thẳng tiếp theo và giá vé.",
                    "Ticket Clerk", "Nhân viên bán vé",
                    "Offer departure times and point to the platform.", "Báo giờ chạy và chỉ hướng sân ga.")
            ]),
        new TopicSeed(
            Slug: "workplace-english",
            TitleTarget: "Workplace English",
            TitleNative: "Tiếng Anh công sở",
            DescriptionTarget: "Communicate clearly in standups, scheduling calls, and team collaborations.",
            DescriptionNative: "Giao tiếp rõ ràng trong họp nhóm, hẹn lịch làm việc và phối hợp công việc.",
            ProficiencyLevel: "A2",
            SortOrder: 3,
            Lessons:
            [
                new LessonSeed(
                    "morning-team-standup",
                    "Morning Team Standup",
                    "Họp nhanh đầu ngày",
                    "Share yesterday's progress, today's plan, and blockers.",
                    "Chia sẻ tiến độ hôm qua, kế hoạch hôm nay và vướng mắc.",
                    "You are giving a 1-minute status update in your team's daily standup.",
                    "Bạn đang báo cáo tiến độ nhanh 1 phút trong buổi họp đầu ngày.",
                    "Meetings",
                    10,
                    "Team Member", "Thành viên nhóm",
                    "Summarize tasks clearly and flag a blocker.", "Tóm tắt công việc và nêu vướng mắc.",
                    "Team Lead", "Trưởng nhóm",
                    "Acknowledge progress and offer support.", "Ghi nhận tiến độ và đề xuất hỗ trợ."),
                new LessonSeed(
                    "rescheduling-a-meeting",
                    "Rescheduling a Meeting",
                    "Dời lịch cuộc họp",
                    "Politely propose a new time slot when conflicts arise.",
                    "Lịch sự đề xuất khung giờ mới khi trùng lịch.",
                    "You need to move a 2 PM sync to tomorrow morning.",
                    "Bạn cần dời cuộc họp lúc 2 giờ chiều sang sáng mai.",
                    "Scheduling",
                    10,
                    "Colleague A", "Đồng nghiệp A",
                    "Explain conflict and propose two alternatives.", "Nêu lý do trùng lịch và gợi ý 2 khung giờ.",
                    "Colleague B", "Đồng nghiệp B",
                    "Check calendar and confirm the best slot.", "Kiểm tra lịch và chốt giờ phù hợp."),
                new LessonSeed(
                    "asking-for-clarification",
                    "Asking for Clarification",
                    "Hỏi làm rõ yêu cầu",
                    "Confirm requirements and deadlines without hesitation.",
                    "Xác nhận lại yêu cầu và hạn chót một cách chuyên nghiệp.",
                    "You want to clarify the scope of a new client deliverable.",
                    "Bạn muốn làm rõ phạm vi một đầu việc mới cho khách hàng.",
                    "Communication",
                    11,
                    "Analyst", "Chuyên viên",
                    "Paraphrase requirements and confirm deadline.", "Diễn giải lại yêu cầu và xác nhận deadline.",
                    "Project Manager", "Quản lý dự án",
                    "Clarify priority items and approve scope.", "Làm rõ ưu tiên và chốt phạm vi."),
                new LessonSeed(
                    "welcoming-a-new-teammate",
                    "Welcoming a New Teammate",
                    "Chào đón đồng nghiệp mới",
                    "Introduce team tools, lunch spots, and offer help.",
                    "Giới thiệu công cụ làm việc, chỗ ăn trưa và hỗ trợ.",
                    "A new teammate joins your department on their first Monday.",
                    "Một đồng nghiệp mới gia nhập phòng ban vào sáng thứ Hai đầu tiên.",
                    "Onboarding",
                    9,
                    "Mentor", "Người hướng dẫn",
                    "Welcome teammate and share onboarding tips.", "Chào đón và chia sẻ kinh nghiệm hòa nhập.",
                    "New Hire", "Nhân sự mới",
                    "Thank teammate and ask about team workflow.", "Cảm ơn và hỏi về quy trình làm việc."),
                new LessonSeed(
                    "giving-constructive-feedback",
                    "Giving Constructive Feedback",
                    "Góp ý mang tính xây dựng",
                    "Highlight strengths and suggest actionable improvements.",
                    "Ghi nhận điểm tốt và đề xuất cải thiện cụ thể.",
                    "You are reviewing a presentation draft with a coworker.",
                    "Bạn đang cùng đồng nghiệp xem lại bản nháp bài thuyết trình.",
                    "Feedback",
                    12,
                    "Reviewer", "Người góp ý",
                    "Praise structure and suggest clearer charts.", "Khen bố cục và gợi ý biểu đồ rõ hơn.",
                    "Presenter", "Người trình bày",
                    "Receive feedback openly and note next steps.", "Tiếp thu cởi mở và ghi chú bước tiếp theo."),
                new LessonSeed(
                    "wrapping-up-a-client-call",
                    "Wrapping Up a Client Call",
                    "Tổng kết cuộc gọi khách hàng",
                    "Recap action items, owners, and follow-up dates.",
                    "Tóm tắt đầu việc, người phụ trách và ngày phản hồi.",
                    "You are closing a productive 30-minute call with a client.",
                    "Bạn đang kết thúc cuộc gọi 30 phút hiệu quả với khách hàng.",
                    "Client",
                    10,
                    "Account Lead", "Phụ trách khách hàng",
                    "Summarize action items and confirm next email.", "Tổng kết đầu việc và hẹn gửi email.",
                    "Client", "Khách hàng",
                    "Confirm priorities and thank the team.", "Xác nhận ưu tiên và cảm ơn nhóm.")
            ])
    ];
}
