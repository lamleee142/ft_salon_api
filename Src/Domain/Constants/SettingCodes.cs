namespace Core.Domain.Constants
{
    public enum SettingCodes
    {
        [Description("Mã hiện tại của thương hiệu")]
        [DefaultValue("0")]
        BRAND_CODE,

        [Description("Mã hiện tại khách hàng")]
        [DefaultValue("0")]
        CUSTOMER_CODE,

        //[Description("Mã hiện tại nhóm khách hàng")]
        //[DefaultValue("0")]
        //CUSTOMER_GROUP_CODE,

        //[Description("Mã hiện tại phương thức thanh toán")]
        //[DefaultValue("0")]
        //PAYMENT_METHOD_CODE,

        //[Description("Mã hiện tại phiếu thanh toán")]
        //[DefaultValue("0")]
        //PAYMENT_ORDER_CODE,

        //[Description("Mã hiện tại ca làm việc")]
        //[DefaultValue("0")]
        //POS_SESSION_CODE,

        [Description("Mã hiện tại sản phẩm")]
        [DefaultValue("0")]
        PRODUCT_CODE,

        [Description("Mã hiện tại nhóm sản phẩm")]
        [DefaultValue("0")]
        PRODUCT_CATEGORY_CODE,

        //[Description("Mã hiện tại kênh bán hàng")]
        //[DefaultValue("0")]
        //SALE_CHANNEL_CODE,

        //[Description("Mã hiện tại đơn bán hàng")]
        //[DefaultValue("0")]
        //SALE_ORDER_CODE,

        [Description("Mã hiện tại chi nhánh")]
        [DefaultValue("0")]
        SITE_CODE,

        [Description("Mã hiện tại chi nhánh salon")]
        [DefaultValue("0")]
        BRANCH_CODE,

        [Description("Mã hiện tại nhân viên")]
        [DefaultValue("0")]
        STAFF_CODE,

        [Description("Mã hiện tại dịch vụ")]
        [DefaultValue("0")]
        SERVICE_CATALOG_CODE,

        [Description("Mã hiện tại ca làm việc")]
        [DefaultValue("0")]
        SHIFT_CODE,

        [Description("Mã hiện tại đặt lịch")]
        [DefaultValue("0")]
        BOOKING_CODE,

        [Description("Mã hiện tại thanh toán")]
        [DefaultValue("0")]
        PAYMENT_CODE,

        [Description("Mã hiện tại hạng thành viên")]
        [DefaultValue("0")]
        LOYALTY_TIER_CODE,

        [Description("Mã hiện tại giao dịch nạp tiền")]
        [DefaultValue("0")]
        PREPAID_TRANSACTION_CODE,

        //[Description("Mã hiện tại vị trí")]
        //[DefaultValue("0")]
        //STOCK_LOCATION_CODE,

        [Description("Mã hiện tại kho")]
        [DefaultValue("0")]
        WAREHOUSE_CODE,

        //[Description("Mã hiện tại nhà cung cấp")]
        //[DefaultValue("0")]
        //SUPPLIER_CODE,

        //[Description("Mã hiện tại nhóm nhà cung cấp")]
        //[DefaultValue("0")]
        //SUPPLIER_GROUP_CODE,

        //[Description("Mã hiện tại phiếu mua hàng")]
        //[DefaultValue("0")]
        //PURCHASE_ORDER_CODE,

        //[Description("Mã hiện tại phiếu nhập hàng")]
        //[DefaultValue("0")]
        //INBOUND_DELIVERY_CODE,

        //[Description("Mã hiện tại phiếu xuất hàng")]
        //[DefaultValue("0")]
        //OUTBOUND_DELIVERY_CODE,

        //[Description("Mã hiện tại phiếu yêu cầu chuyển hàng")]
        //[DefaultValue("0")]
        //STOCK_TRANSFER_ORDER_CODE,

        [Description("Mã hiện tại sản phẩm trong kho")]
        [DefaultValue("0")]
        STOCK_ITEM_CODE,

        //[Description("Mã hiện tại phiếu nhập hàng sản phẩm trong kho")]
        //[DefaultValue("0")]
        //PURCHASE_ORDER_STOCK_ITEM,

        //[Description("Mã hiện tại phiếu xuất hủy")]
        //[DefaultValue("0")]
        //STOCK_DAMAGE_CODE,

        [Description("Mã hiện tại phiếu kiểm kho")]
        [DefaultValue("0")]
        STOCK_TAKE_CODE,

        [Description("Mã hiện tại phiếu điều chỉnh kho")]
        [DefaultValue("0")]
        STOCK_ADJUSTMENT_CODE,

        //[Description("Mã hiện tại phiếu thanh toán phiếu mua hàng")]
        //[DefaultValue("0")]
        //PAYMENT_ORDER_PURCHASE_ORDER_CODE,

        //[Description("Mã hiện tại phiếu thanh toán đơn bán hàng")]
        //[DefaultValue("0")]
        //PAYMENT_ORDER_SALE_ORDER_CODE,

        //[Description("KiotViet Client Id")]
        //[DefaultValue(null)]
        //KiotVietClientId,

        //[Description("KiotViet Client Secret")]
        //[DefaultValue(null)]
        //KiotVietClientSecret,

        //[Description("KiotViet Retailer")]
        //[DefaultValue(null)]
        //KiotVietRetailer,

        [Description("Link chính sách")]
        [DefaultValue("https://Core.dev.zenith.eggstech.io/Core-app-privacy-policy")]
        PolicyLink,

        //[Description("Mã hiện tại đơn trả hàng")]
        //[DefaultValue("0")]
        //RETURN_SALE_ORDER_CODE,

        //[Description("Mã hiện tại phiếu thanh toán đơn trả hàng")]
        //[DefaultValue("0")]
        //PAYMENT_ORDER_RETURN_SALE_ORDER_CODE,

        //[Description("Mã hiện tại đơn đổi hàng")]
        //[DefaultValue("0")]
        //EXCHANGE_SALE_ORDER_CODE,

        //[Description("Mã hiện tại bảng lương")]
        //[DefaultValue("0")]
        //PAYMENT_SHEET_CODE,

        //[Description("Mã hiện tại phiếu lương")]
        //[DefaultValue("0")]
        //PAYMENT_SHEET_ITEM_CODE,

        //[Description("Mã hiện tại phiếu thanh toán đơn đổi hàng")]
        //[DefaultValue("0")]
        //PAYMENT_ORDER_EXCHANGE_SALE_ORDER_CODE,

        //[Description("Mã hiện tại phiếu thu")]
        //[DefaultValue("0")]
        //PAYMENT_ORDER_RECEIVE,

        //[Description("Mã hiện tại phiếu chi")]
        //[DefaultValue("0")]
        //PAYMENT_ORDER_PAYMENT,

        //[Description("Mã hiện tại đợt phát hành coupon")]
        //[DefaultValue("0")]
        //COUPON_CAMPAIGN,

        //[Description("Mã hiện tại đợt phát hành voucher")]
        //[DefaultValue("0")]
        //VOUCHER_CAMPAIGN,

        //[Description("Mã hiện tại chương trình khuyến mãi")]
        //[DefaultValue("0")]
        //PROMOTION_CAMPAIGN,

        //[Description("Mã hiện tại đơn đặt hàng")]
        //[DefaultValue("0")]
        //PRE_ORDER_CODE,

        //[Description("Mã hiện tại phiếu thanh toán đơn đặt hàng")]
        //[DefaultValue("0")]
        //PAYMENT_ORDER_PRE_ORDER_CODE,

        //[Description("Batch size")]
        //[DefaultValue("30")]
        //BATCH_SIZE,

        //[Description("Max Degree Of Parallelism")]
        //[DefaultValue("4")]
        //MAX_DEGREE_OF_PARALLELSIM,

        //[Description("Mã hiện tại phiếu điều chỉnh nợ")]
        //[DefaultValue("0")]
        //DEBT_ADJUSTMENT_CODE,

        [Description("Danh sách các trường dữ liệu")]
        [DefaultValue("")]
        FIELD_NAME,

        //[Description("Thời gian sống của mã xác nhận nhân viên (phút)")]
        //[DefaultValue("5")]
        //STAFF_VERFICATION_CODE_EXPIRE_IN,

        //[Description("Đường dẫn chấm công")]
        //[DefaultValue("https://pos.app.riviu.com.vn/time-sheet-mobile/login")]
        //STAFF_CHECK_HOST,

        //[Description("Secrect key chấm công nhân viên")]
        //[DefaultValue("24N1O3AVDXKISJK4VSN5YN3722V3UHXW9QB3K0WQ0LFUXMYEXJ0PGJWFZQT14CN77SG6401IW6P5R37CY0QH2FCBS11H4SCOS3EUM2X9G81MV3XL5MBAEXCZ7KU4X944")]
        //STAFF_CHECK_SECRECT_KEY,

        //[Description("Ngày bắt đầu tính lương")]
        //[DefaultValue("1")]
        //SALARY_START_DATE,

        //[Description("Tự động tạo bảng lương")]
        //[DefaultValue("false")]
        //AUTO_GENERATE_PAYMENT_SHEET,

        //[Description("Tự động cập nhật bảng lương")]
        //[DefaultValue("false")]
        //AUTO_UPDATE_PAYMENT_SHEET,

        //[Description("Số giờ của ngày công chuẩn")]
        //[DefaultValue(8)]
        //STANDARD_WORKING_DAY_HOUR,

        //[Description("Có tính nữa ngày công")]
        //[DefaultValue("true")]
        //HALF_WORKING_DAY,

        //[Description("Tính nữa ngày công nếu làm việc ít hơn")]
        //[DefaultValue("270")]
        //HALF_WORKING_DAY_HOUR,

        //[Description("Tính đi muộn")]
        //[DefaultValue("false")]
        //IS_LATE_FOR_WORK,

        //[Description("Đi muộn sau")]
        //[DefaultValue("0")]
        //MINUTE_LATE_FOR_WORK,

        //[Description("Tính về sớm")]
        //[DefaultValue("false")]
        //IS_COME_BACK_EARLY,

        //[Description("Về sớm trước (phút)")]
        //[DefaultValue("0")]
        //MINUTE_COME_BACK_EARLY,

        //[Description("Tính làm thêm giờ trước ca")]
        //[DefaultValue("false")]
        //IS_OT_BEFORE,

        //[Description("Làm thêm giờ trước ca (phút)")]
        //[DefaultValue("0")]
        //MINUTE_OT_BEFORE,

        //[Description("Tính làm thêm giờ sau ca")]
        //[DefaultValue("false")]
        //IS_OT_AFTER,

        //[Description("Làm thêm giờ sau ca (phút)")]
        //[DefaultValue("0")]
        //MINUTE_OT_AFTER,

        //[Description("Cho phép chấm 1 lượt Vào - Ra khi làm nhiều ca liên tục")]
        //[DefaultValue("false")]
        //MULTIPLE_CHECK,

        //[Description("Ghi nhận cho tối đa")]
        //[DefaultValue("2")]
        //MAX_WORKING_SHIFT,

        //[Description("Mỗi ca cách nhau tối đa (giờ)")]
        //[DefaultValue("0")]
        //MAX_TIME_BETWEEN_WORKING_SHIFT_HOUR,

        //[Description("Mỗi ca cách nhau tối đa (phút)")]
        //[DefaultValue("0")]
        //MAX_TIME_BETWEEN_WORKING_SHIFT_MINUTE,

        //[Description("Chấm công qua thiết bị di động")]
        //[DefaultValue("false")]
        //CHECK_BY_MOBILE_DEVICE,

        //[Description("Chấm công thủ công ở bảng chấm công - Theo giờ bắt đầu và kết thúc ca")]
        //[DefaultValue("false")]
        //CHECK_BY_WORKING_SHIFT_TIME,

        //[Description("Chấm công thủ công ở bảng chấm công - Theo giờ chấm công thực tế")]
        //[DefaultValue("true")]
        //CHECK_BY_ACTUAL_TIME,

        //[Description("Số dòng tối đa file excel import")]
        //[DefaultValue("5000")]
        //MAX_ROW_EXCEL,

        //[Description("Thời gian sống của token điểm danh (phút)")]
        //[DefaultValue("10080")]
        //TIME_LIFE_CHECK_SESSION,

        //[Description("Secrect key token chấm công")]
        //[DefaultValue("24N1O3AVDX")]
        //STAFF_CHECK_TOKEN_SECRECT_KEY,

        [Description("Amis access token")]
        [DefaultValue("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJwYXlsb2FkZGF0YSI6Ik9NdVc2dytKL0o4dWN0ZUVwQ2x4dkY4SzQwcEM4SlI1QWlQMzRpRlg3MmxwV0Z5UFRjV0ZqOHAyem5sbDN6dVhpdE1KMHF5b25waVFRdzhXTjUwUUxiNThqblJvYi9qL3pTTFN0QllybzFHeVF3amVSOW90SkhOQzdKd2xwOUhIUDg0dWpySDlVTDdtUkNzenJ0eTE1ZlB2WnNXeWRya25oMUJUOWJmWlJOZ2Z2bkpkbUUreGdlZjFuSFV4VmFsSW1ENE01K3RKQ0gveGlxQ3JxS0ZKY1p5eWQ1QUtySDNyMnJJMnM2RGdEVFk9IiwiZXhwIjoxNzQ3MTI4NzYyLCJpc3MiOiJNSVNBIiwiYXVkIjoiQU1JU0NSTTIifQ.-EkOeUTlln0kDXWawftetDt7NLSKipvLHQo2FbS4dVU")]
        MISA_ACCESS_TOKEN,

        [Description("Amis client id")]
        [DefaultValue("Eggstech")]
        MISA_CLIENT_ID,

        [Description("Amis client secret")]
        [DefaultValue("Eggstech")]
        MISA_CLIENT_SECRET,

        [Description("Số lượng tối thiểu để thành đơn dây")]
        [DefaultValue("200")]
        BULK_MIN_QUANTITY,

        [Description("Số tiền thanh toán tối thiếu của ví xu")]
        [DefaultValue("50000")]
        PROMOTION_WALLET_STEP,

        [Description("Số tiền thanh toán MPos tối đa mỗi ngày")]
        [DefaultValue("100000000")]
        MAX_AMOUNT_MPOS_PER_DAY,

        [Description("Khoảng cách tối đa cho phép để thực hiện Checkin/Checkout")]
        [DefaultValue("50")]
        MaxDistanceCheckinAllowed,

        [Description("Thời gian gửi tracking")]
        [DefaultValue("5")]
        TrackingInterval,
    }
}
