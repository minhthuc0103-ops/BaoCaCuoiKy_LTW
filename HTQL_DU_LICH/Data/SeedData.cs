using HTQL_DU_LICH.Models;

namespace HTQL_DU_LICH.Data
{
    // Seed dữ liệu mẫu: tài khoản, kho địa điểm, và 2 chuyến đi demo
    // (1 chuyến nhóm có chia đều + tất toán, 1 chuyến cá nhân có phiếu riêng).
    public static class SeedData
    {
        public static void Initialize(AppDbContext db)
        {
            // 1) Tài khoản Admin
            // 1) Tài khoản Admin (chỉ quản trị, không tham gia chuyến đi)
            GetOrCreateUser(db, "Quản trị viên", "admin@tripplace.com", "admin123", "Admin");

            // 2) Vài tài khoản User mẫu để làm thành viên nhóm
            var demo = GetOrCreateUser(db, "Người dùng Demo", "user@tripplace.com", "user123", "User");
            var an = GetOrCreateUser(db, "Nguyễn Văn An", "an@gmail.com", "123", "User");
            var binh = GetOrCreateUser(db, "Trần Thị Bình", "binh@gmail.com", "123", "User");
            GetOrCreateUser(db, "Lê Văn Cường", "cuong@gmail.com", "123", "User");
            db.SaveChanges();

            // 3) Kho địa điểm
            if (!db.Places.Any())
            {
                db.Places.AddRange(
                    new Place { Name = "Vịnh Hạ Long", City = "Quảng Ninh", Category = "Biển", EstimatedPrice = 290000, Address = "TP. Hạ Long", Description = "Di sản thiên nhiên thế giới với hàng nghìn đảo đá vôi.", ImageUrl = "https://placehold.co/600x400?text=Ha+Long" },
                    new Place { Name = "Phố cổ Hội An", City = "Quảng Nam", Category = "Di tích", EstimatedPrice = 120000, Address = "TP. Hội An", Description = "Phố cổ với đèn lồng rực rỡ về đêm.", ImageUrl = "https://placehold.co/600x400?text=Hoi+An" },
                    new Place { Name = "Bà Nà Hills", City = "Đà Nẵng", Category = "Vui chơi", EstimatedPrice = 850000, Address = "Hòa Vang", Description = "Khu du lịch trên núi với Cầu Vàng nổi tiếng.", ImageUrl = "https://placehold.co/600x400?text=Ba+Na" },
                    new Place { Name = "Chùa Linh Ứng", City = "Đà Nẵng", Category = "Tâm linh", EstimatedPrice = 0, Address = "Bán đảo Sơn Trà", Description = "Ngôi chùa với tượng Phật Bà cao nhất Việt Nam.", ImageUrl = "https://placehold.co/600x400?text=Linh+Ung" },
                    new Place { Name = "Đồi chè Cầu Đất", City = "Lâm Đồng", Category = "Thiên nhiên", EstimatedPrice = 50000, Address = "Đà Lạt", Description = "Đồi chè xanh mướt, săn mây buổi sáng.", ImageUrl = "https://placehold.co/600x400?text=Cau+Dat" },
                    new Place { Name = "Chợ Bến Thành", City = "TP. Hồ Chí Minh", Category = "Ẩm thực", EstimatedPrice = 0, Address = "Quận 1", Description = "Khu chợ biểu tượng, thiên đường ẩm thực và mua sắm.", ImageUrl = "https://placehold.co/600x400?text=Ben+Thanh" }
                );
                db.SaveChanges();
            }

            // 4) Chuyến đi NHÓM mẫu (chia đều + tất toán) - Demo làm trưởng nhóm
            if (!db.Trips.Any(t => t.TripName == "Tour Đà Nẵng 3N2Đ (mẫu)"))
            {
                var tripG = new Trip
                {
                    TripName = "Tour Đà Nẵng 3N2Đ (mẫu)",
                    Destination = "Đà Nẵng",
                    Budget = 10000000,
                    StartDate = DateTime.Now.AddDays(7),
                    EndDate = DateTime.Now.AddDays(9),
                    LeaderId = demo.UserId
                };
                db.Trips.Add(tripG);
                db.SaveChanges();

                // Thành viên: An, Bình (cùng trưởng nhóm Demo -> tổng 3 người)
                db.TripMembers.AddRange(
                    new TripMember { TripId = tripG.TripId, UserId = an.UserId, JoinDate = DateTime.Now, Status = "Accepted" },
                    new TripMember { TripId = tripG.TripId, UserId = binh.UserId, JoinDate = DateTime.Now, Status = "Accepted" }
                );
                db.SaveChanges();

                // Người tham gia chia tiền = 3 người
                var ids = new[] { demo.UserId, an.UserId, binh.UserId };

                AddSplitExpense(db, tripG.TripId, demo.UserId, 3000000, "Tiền khách sạn 2 đêm", ids);
                AddSplitExpense(db, tripG.TripId, an.UserId, 1500000, "Ăn uống", ids);
                AddSplitExpense(db, tripG.TripId, binh.UserId, 2550000, "Vé Bà Nà Hills", ids);

                // Thêm vài địa điểm vào chuyến
                LinkPlace(db, tripG.TripId, demo.UserId, "Bà Nà Hills", 1);
                LinkPlace(db, tripG.TripId, demo.UserId, "Chùa Linh Ứng", 2);
                LinkPlace(db, tripG.TripId, an.UserId, "Phố cổ Hội An", 3);
                db.SaveChanges();
            }

            // 5) Chuyến đi CÁ NHÂN mẫu (phiếu riêng) - chỉ mình Demo
            if (!db.Trips.Any(t => t.TripName == "Đi Đà Lạt một mình (mẫu)"))
            {
                var tripS = new Trip
                {
                    TripName = "Đi Đà Lạt một mình (mẫu)",
                    Destination = "Đà Lạt",
                    Budget = 2000000,
                    StartDate = DateTime.Now.AddDays(14),
                    EndDate = DateTime.Now.AddDays(15),
                    LeaderId = demo.UserId
                };
                db.Trips.Add(tripS);
                db.SaveChanges();

                // 1 người -> phiếu riêng (split cho chính Demo)
                AddSplitExpense(db, tripS.TripId, demo.UserId, 800000, "Vé xe + cà phê", new[] { demo.UserId });
                LinkPlace(db, tripS.TripId, demo.UserId, "Đồi chè Cầu Đất", 1);
                db.SaveChanges();
            }

            // 6) Gói tour mẫu (theo tỉnh/thành)
            if (!db.TourPackages.Any())
            {
                db.TourPackages.AddRange(
                    new TourPackage { City = "Đà Nẵng", Name = "Đà Nẵng tiết kiệm 2N1Đ", PricePerPerson = 2500000, DurationText = "2N1Đ", Hotel = "Khách sạn 3 sao trung tâm", IncludedPlaces = "Cầu Rồng, Ngũ Hành Sơn, Biển Mỹ Khê", Description = "Gói cơ bản, đi các điểm miễn phí và gần trung tâm.", ImageUrl = "https://placehold.co/600x400?text=Da+Nang" },
                    new TourPackage { City = "Đà Nẵng", Name = "Đà Nẵng cao cấp 3N2Đ", PricePerPerson = 10000000, DurationText = "3N2Đ", Hotel = "Resort 5 sao ven biển", IncludedPlaces = "Bà Nà Hills, Hội An, Cầu Rồng, Ngũ Hành Sơn, Tam Kỳ", Description = "Gói đầy đủ gồm vé Bà Nà, khách sạn 5 sao, xe đưa đón.", ImageUrl = "https://placehold.co/600x400?text=Da+Nang+VIP" },
                    new TourPackage { City = "Hà Nội", Name = "Hà Nội phố cổ 2N1Đ", PricePerPerson = 3000000, DurationText = "2N1Đ", Hotel = "Khách sạn phố cổ", IncludedPlaces = "Hồ Gươm, Văn Miếu, Lăng Bác, phố cổ", Description = "Khám phá thủ đô ngàn năm văn hiến.", ImageUrl = "https://placehold.co/600x400?text=Ha+Noi" },
                    new TourPackage { City = "Huế", Name = "Huế di sản 2N1Đ", PricePerPerson = 2800000, DurationText = "2N1Đ", Hotel = "Khách sạn ven sông Hương", IncludedPlaces = "Đại Nội, Lăng Tự Đức, Chùa Thiên Mụ", Description = "Tham quan cố đô và các lăng tẩm.", ImageUrl = "https://placehold.co/600x400?text=Hue" },
                    new TourPackage { City = "TP. Hồ Chí Minh", Name = "Sài Gòn năng động 2N1Đ", PricePerPerson = 3200000, DurationText = "2N1Đ", Hotel = "Khách sạn Quận 1", IncludedPlaces = "Chợ Bến Thành, Dinh Độc Lập, Nhà thờ Đức Bà, Bưu điện TP", Description = "Trải nghiệm thành phố sôi động nhất Việt Nam.", ImageUrl = "https://placehold.co/600x400?text=Sai+Gon" }
                );
                db.SaveChanges();
            }

            // 7) 1 đơn đăng ký mẫu (chờ admin duyệt) cho user demo
            if (!db.Bookings.Any())
            {
                var pkg = db.TourPackages.FirstOrDefault(p => p.City == "Đà Nẵng");
                if (pkg != null)
                {
                    db.Bookings.Add(new Booking
                    {
                        UserId = demo.UserId,
                        PackageId = pkg.PackageId,
                        NumPeople = 2,
                        TotalAmount = pkg.PricePerPerson * 2,
                        Status = BookingStatus.DaChuyenKhoan,
                        CreatedDate = DateTime.Now
                    });
                    db.SaveChanges();
                }
            }
        }

        // ---- Helpers ----

        private static User GetOrCreateUser(AppDbContext db, string fullName, string email, string password, string role)
        {
            var u = db.Users.FirstOrDefault(x => x.Email == email);
            if (u == null)
            {
                u = new User { FullName = fullName, Email = email, PasswordHash = password, Role = role };
                db.Users.Add(u);
            }
            return u;
        }

        // Tạo 1 khoản chi + chia đều cho danh sách người tham gia (phần lẻ dồn người cuối)
        private static void AddSplitExpense(AppDbContext db, int tripId, int paidBy, decimal amount, string desc, int[] participantIds)
        {
            var expense = new Expense
            {
                TripId = tripId,
                PaidBy = paidBy,
                Amount = amount,
                Description = desc,
                ExpenseDate = DateTime.Now,
                ExpenseSplits = new List<ExpenseSplit>()
            };

            int n = participantIds.Length;
            decimal baseShare = Math.Round(amount / n, 0, MidpointRounding.AwayFromZero);
            decimal acc = 0;
            for (int i = 0; i < n; i++)
            {
                decimal share = (i == n - 1) ? (amount - acc) : baseShare;
                acc += baseShare;
                expense.ExpenseSplits.Add(new ExpenseSplit { UserId = participantIds[i], Amount = share });
            }
            db.Expenses.Add(expense);
        }

        private static void LinkPlace(AppDbContext db, int tripId, int addedBy, string placeName, int order)
        {
            var place = db.Places.FirstOrDefault(p => p.Name == placeName);
            if (place == null) return;
            db.TripPlaces.Add(new TripPlace
            {
                TripId = tripId,
                PlaceId = place.PlaceId,
                AddedByUserId = addedBy,
                VisitOrder = order,
                AddedDate = DateTime.Now
            });
        }
    }
}
