const loading = `
<div id="notification-container" class="position-relative" style="min-height: 300px;">
    <div class="text-center py-5 loading-spinner">
        <div class="spinner-border text-primary" role="status">
            <span class="visually-hidden">Đang tải...</span>
        </div>
        <p class="mt-2 text-muted">Đang lấy thông báo...</p>
    </div>
</div>
`;
function loadNotifications(type) {
    $("#notification-container").show().html(loading);
    $.ajax({
        url: "/Notification/GetNotiByType",
        type: "POST",
        data: { type: type },
        success: function (response) {
            $("#notification-container").hide().html(response).fadeIn();
            const count = $(".notification-item").length;
            $("#noti-count").text(count + " thông báo");
        },
        error(err) {
            console.error(err);
        }
    })
}
$(document).ready(function () {
    //switch tab
    $(".btn-filter").on("click", function () {
        const type = $(this).data("type");
        console.log(type);
        $(".btn-filter").removeClass("active");
        $(this).addClass("active");
        loadNotifications(type);
    });
    $("#notification-container").on("click", ".list-group-item .delete-noti", function () {
        const id = $(this).data("id");
        console.log("id: ", id);
        if (confirm("Bạn có chắc muốn xóa thông báo này")) {
            $.ajax({
                url: "/Notification/DeleteNotification",
                type: "POST",
                data: { id: id },
                success: function (res) {
                    console.log(res);
                    if (res.success) {
                        alert(`${res.message}`);
                        loadNotifications($(".btn-filter.active").data("type"));
                    } else {
                        alert(`${res.message}`);
                    }
                }
            });
        }
        
    })
});