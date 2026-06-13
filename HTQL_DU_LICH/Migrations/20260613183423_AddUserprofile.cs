@using Microsoft.AspNetCore.Http
@inject IHttpContextAccessor HttpContextAccessor

@{
    var session = HttpContextAccessor.HttpContext.Session;
var userEmail = session.GetString("UserEmail");
var userName = session.GetString("UserName");
var role = session.GetString("Role");
bool isAdmin = role == "Admin";
}

< !DOCTYPE html >
< html lang = "en" >
< head >
    < meta charset = "utf-8" />
    < meta name = "viewport" content = "width=device-width, initial-scale=1.0" />
    < title > TRIPPLACE - Quản lý du lịch</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;500;600;700;800&display=swap" rel="stylesheet">
    <link href="/css/tripplace.css?v=2" rel="stylesheet">
</head>
<body>

    <div class= "d-flex" style = "min-height: 100vh;" >

        @if(userEmail != null)
        {
            < div class= "tp-sidebar text-white p-3" style = "width: 250px; flex-shrink: 0;" >
                < h5 >< a href = "/Home/Index" class= "text-white text-decoration-none" > TRIPPLACE </ a ></ h5 >
                < div class= "small text-secondary mb-2" >
                    👤 @userName
                    @if(isAdmin)
{
                        < span class= "badge bg-warning text-dark" > Admin </ span >
                    }
                </ div >
                < hr />
                @if(isAdmin)
                {
                    < div class= "small text-uppercase text-secondary mb-1" > Quản trị </ div >
                    < ul class= "nav nav-pills flex-column mb-auto" >
                        < li >< a href = "/Admin/Index" class= "nav-link text-warning" >🛠️ Dashboard Admin</a></li>
                        <li><a href = "/Admin/Packages" class= "nav-link text-warning" >🧭 Quản lý gói tour</a></li>
                        <li><a href="/Admin/Bookings" class= "nav-link text-warning" >📋 Duyệt đăng ký</a></li>
                    </ul>
                }
                else
{
                    < ul class= "nav nav-pills flex-column mb-auto" >
                        < li class= "nav-item" >< a href = "/Tour/Index" class= "nav-link text-white" >🗺️ Địa điểm tham quan</a></li>
                        <li><a href="/Tour/History" class= "nav-link text-white" >🧳 Lịch sử chuyến đi</a></li>
                        <li><a href="/Profile/Index" class= "nav-link text-white" >👤 Hồ sơ cá nhân</a></li>
                    </ul>
                }

                < hr />
                < a href = "/Account/Logout" class= "nav-link text-danger" >🚪 Đăng xuất</a>
            </div>
        }

        < div class= "flex-grow-1 bg-light" >
            < main class= "p-4" >
                @RenderBody()
            </ main >
        </ div >
    </ div >

    < script src = "https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js" ></ script >
    @await RenderSectionAsync("Scripts", required: false)
</ body >
</ html >