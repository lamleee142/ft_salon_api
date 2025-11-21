namespace Core.Domain.Constants
{
    public enum TransactionTypes
    {
        [Description("Khác")]
        [CodeValue("OTHERS")]
        Others = -1,

        // ----------------------
        // Thu (Receive) từ 1 đến 100
        // ----------------------

        [Description("Thu Trả hàng Vào Ví chính")]
        [CodeValue("RECEIVE_RETURN_TO_MAIN_WALLET")]
        ReceiveReturnToMainWallet = 1,

        [Description("Thu Trả hàng Vào Ví xu")]
        [CodeValue("RECEIVE_RETURN_TO_PROMOTION_WALLET")]
        ReceiveReturnToPromotionWallet = 2,

        [Description("Thu Trả hàng Vào Công nợ")]
        [CodeValue("RECEIVE_RETURN_TO_DEBT")]
        ReceiveReturnToDebt = 3,

        [Description("Thu Trả hàng Vào Chuyển khoản")]
        [CodeValue("RECEIVE_RETURN_TO_TRANSFER")]
        ReceiveReturnToTransfer = 4,

        [Description("Thu Trả hàng Vào Tiền mặt")]
        [CodeValue("RECEIVE_RETURN_TO_CASH")]
        ReceiveReturnToCash = 5,

        [Description("Thu Trả hàng Từ Ví chính")]
        [CodeValue("RECEIVE_RETURN_FROM_MAIN_WALLET")]
        ReceiveReturnFromMainWallet = 6,

        [Description("Thu Trả hàng Từ Ví xu")]
        [CodeValue("RECEIVE_RETURN_FROM_PROMOTION_WALLET")]
        ReceiveReturnFromPromotionWallet = 7,

        [Description("Thu Trả hàng Từ Công nợ")]
        [CodeValue("RECEIVE_RETURN_FROM_DEBT")]
        ReceiveReturnFromDebt = 8,

        [Description("Thu Trả hàng Từ Chuyển khoản")]
        [CodeValue("RECEIVE_RETURN_FROM_TRANSFER")]
        ReceiveReturnFromTransfer = 9,

        [Description("Thu Trả hàng Từ Tiền mặt")]
        [CodeValue("RECEIVE_RETURN_FROM_CASH")]
        ReceiveReturnFromCash = 10,

        [Description("Thu Đơn đặt hàng Vào Ví chính")]
        [CodeValue("RECEIVE_ORDER_TO_MAIN_WALLET")]
        ReceiveOrderToMainWallet = 11,

        [Description("Thu Đơn đặt hàng Vào Ví xu")]
        [CodeValue("RECEIVE_ORDER_TO_PROMOTION_WALLET")]
        ReceiveOrderToPromotionWallet = 12,

        [Description("Thu Đơn đặt hàng Vào Công nợ")]
        [CodeValue("RECEIVE_ORDER_TO_DEBT")]
        ReceiveOrderToDebt = 13,

        [Description("Thu Đơn đặt hàng Vào Chuyển khoản")]
        [CodeValue("RECEIVE_ORDER_TO_TRANSFER")]
        ReceiveOrderToTransfer = 14,

        [Description("Thu Đơn đặt hàng Vào Tiền mặt")]
        [CodeValue("RECEIVE_ORDER_TO_CASH")]
        ReceiveOrderToCash = 15,

        [Description("Thu Đơn đặt hàng Từ Ví chính")]
        [CodeValue("RECEIVE_ORDER_FROM_MAIN_WALLET")]
        ReceiveOrderFromMainWallet = 16,

        [Description("Thu Đơn đặt hàng Từ Ví xu")]
        [CodeValue("RECEIVE_ORDER_FROM_PROMOTION_WALLET")]
        ReceiveOrderFromPromotionWallet = 17,

        [Description("Thu Đơn đặt hàng Từ Công nợ")]
        [CodeValue("RECEIVE_ORDER_FROM_DEBT")]
        ReceiveOrderFromDebt = 18,

        [Description("Thu Đơn đặt hàng Từ Chuyển khoản")]
        [CodeValue("RECEIVE_ORDER_FROM_TRANSFER")]
        ReceiveOrderFromTransfer = 19,

        [Description("Thu Đơn đặt hàng Từ Tiền mặt")]
        [CodeValue("RECEIVE_ORDER_FROM_CASH")]
        ReceiveOrderFromCash = 20,

        [Description("Thu Công nợ Vào Ví chính")]
        [CodeValue("RECEIVE_DEBT_TO_MAIN_WALLET")]
        ReceiveDebtToMainWallet = 21,

        [Description("Thu Công nợ Vào Ví xu")]
        [CodeValue("RECEIVE_DEBT_TO_PROMOTION_WALLET")]
        ReceiveDebtToPromotionWallet = 22,

        [Description("Thu Công nợ Vào Công nợ")]
        [CodeValue("RECEIVE_DEBT_TO_DEBT")]
        ReceiveDebtToDebt = 23,

        [Description("Thu Công nợ Vào Chuyển khoản")]
        [CodeValue("RECEIVE_DEBT_TO_TRANSFER")]
        ReceiveDebtToTransfer = 24,

        [Description("Thu Công nợ Vào Tiền mặt")]
        [CodeValue("RECEIVE_DEBT_TO_CASH")]
        ReceiveDebtToCash = 25,

        [Description("Thu Công nợ Từ Ví chính")]
        [CodeValue("RECEIVE_DEBT_FROM_MAIN_WALLET")]
        ReceiveDebtFromMainWallet = 26,

        [Description("Thu Công nợ Từ Ví xu")]
        [CodeValue("RECEIVE_DEBT_FROM_PROMOTION_WALLET")]
        ReceiveDebtFromPromotionWallet = 27,

        [Description("Thu Công nợ Từ Công nợ")]
        [CodeValue("RECEIVE_DEBT_FROM_DEBT")]
        ReceiveDebtFromDebt = 28,

        [Description("Thu Công nợ Từ Chuyển khoản")]
        [CodeValue("RECEIVE_DEBT_FROM_TRANSFER")]
        ReceiveDebtFromTransfer = 29,

        [Description("Thu Công nợ Từ Tiền mặt")]
        [CodeValue("RECEIVE_DEBT_FROM_CASH")]
        ReceiveDebtFromCash = 30,

        [Description("Thu Ví tiền Vào Ví chính")]
        [CodeValue("RECEIVE_WALLET_TO_MAIN_WALLET")]
        ReceiveWalletToMainWallet = 31,

        [Description("Thu Ví tiền Vào Ví xu")]
        [CodeValue("RECEIVE_WALLET_TO_PROMOTION_WALLET")]
        ReceiveWalletToPromotionWallet = 32,

        [Description("Thu Ví tiền Vào Công nợ")]
        [CodeValue("RECEIVE_WALLET_TO_DEBT")]
        ReceiveWalletToDebt = 33,

        [Description("Thu Ví tiền Vào Chuyển khoản")]
        [CodeValue("RECEIVE_WALLET_TO_TRANSFER")]
        ReceiveWalletToTransfer = 34,

        [Description("Thu Ví tiền Vào Tiền mặt")]
        [CodeValue("RECEIVE_WALLET_TO_CASH")]
        ReceiveWalletToCash = 35,

        [Description("Thu Ví tiền Từ Ví chính")]
        [CodeValue("RECEIVE_WALLET_FROM_MAIN_WALLET")]
        ReceiveWalletFromMainWallet = 36,

        [Description("Thu Ví tiền Từ Ví xu")]
        [CodeValue("RECEIVE_WALLET_FROM_PROMOTION_WALLET")]
        ReceiveWalletFromPromotionWallet = 37,

        [Description("Thu Ví tiền Từ Công nợ")]
        [CodeValue("RECEIVE_WALLET_FROM_DEBT")]
        ReceiveWalletFromDebt = 38,

        [Description("Thu Ví tiền Từ Chuyển khoản")]
        [CodeValue("RECEIVE_WALLET_FROM_TRANSFER")]
        ReceiveWalletFromTransfer = 39,

        [Description("Thu Ví tiền Từ Tiền mặt")]
        [CodeValue("RECEIVE_WALLET_FROM_CASH")]
        ReceiveWalletFromCash = 40,

        // ----------------------
        // Chi (Payment) từ 101 trở đi
        // ----------------------

        [Description("Chi Trả hàng Vào Ví chính")]
        [CodeValue("PAYMENT_RETURN_TO_MAIN_WALLET")]
        PaymentReturnToMainWallet = 101,

        [Description("Chi Trả hàng Vào Ví xu")]
        [CodeValue("PAYMENT_RETURN_TO_PROMOTION_WALLET")]
        PaymentReturnToPromotionWallet = 102,

        [Description("Chi Trả hàng Vào Công nợ")]
        [CodeValue("PAYMENT_RETURN_TO_DEBT")]
        PaymentReturnToDebt = 103,

        [Description("Chi Trả hàng Vào Chuyển khoản")]
        [CodeValue("PAYMENT_RETURN_TO_TRANSFER")]
        PaymentReturnToTransfer = 104,

        [Description("Chi Trả hàng Vào Tiền mặt")]
        [CodeValue("PAYMENT_RETURN_TO_CASH")]
        PaymentReturnToCash = 105,

        [Description("Chi Trả hàng Từ Ví chính")]
        [CodeValue("PAYMENT_RETURN_FROM_MAIN_WALLET")]
        PaymentReturnFromMainWallet = 106,

        [Description("Chi Trả hàng Từ Ví xu")]
        [CodeValue("PAYMENT_RETURN_FROM_PROMOTION_WALLET")]
        PaymentReturnFromPromotionWallet = 107,

        [Description("Chi Trả hàng Từ Công nợ")]
        [CodeValue("PAYMENT_RETURN_FROM_DEBT")]
        PaymentReturnFromDebt = 108,

        [Description("Chi Trả hàng Từ Chuyển khoản")]
        [CodeValue("PAYMENT_RETURN_FROM_TRANSFER")]
        PaymentReturnFromTransfer = 109,

        [Description("Chi Trả hàng Từ Tiền mặt")]
        [CodeValue("PAYMENT_RETURN_FROM_CASH")]
        PaymentReturnFromCash = 110,

        [Description("Chi Đơn đặt hàng Vào Ví chính")]
        [CodeValue("PAYMENT_ORDER_TO_MAIN_WALLET")]
        PaymentOrderToMainWallet = 111,

        [Description("Chi Đơn đặt hàng Vào Ví xu")]
        [CodeValue("PAYMENT_ORDER_TO_PROMOTION_WALLET")]
        PaymentOrderToPromotionWallet = 112,

        [Description("Chi Đơn đặt hàng Vào Công nợ")]
        [CodeValue("PAYMENT_ORDER_TO_DEBT")]
        PaymentOrderToDebt = 113,

        [Description("Chi Đơn đặt hàng Vào Chuyển khoản")]
        [CodeValue("PAYMENT_ORDER_TO_TRANSFER")]
        PaymentOrderToTransfer = 114,

        [Description("Chi Đơn đặt hàng Vào Tiền mặt")]
        [CodeValue("PAYMENT_ORDER_TO_CASH")]
        PaymentOrderToCash = 115,

        [Description("Chi Đơn đặt hàng Từ Ví chính")]
        [CodeValue("PAYMENT_ORDER_FROM_MAIN_WALLET")]
        PaymentOrderFromMainWallet = 116,

        [Description("Chi Đơn đặt hàng Từ Ví xu")]
        [CodeValue("PAYMENT_ORDER_FROM_PROMOTION_WALLET")]
        PaymentOrderFromPromotionWallet = 117,

        [Description("Chi Đơn đặt hàng Từ Công nợ")]
        [CodeValue("PAYMENT_ORDER_FROM_DEBT")]
        PaymentOrderFromDebt = 118,

        [Description("Chi Đơn đặt hàng Từ Chuyển khoản")]
        [CodeValue("PAYMENT_ORDER_FROM_TRANSFER")]
        PaymentOrderFromTransfer = 119,

        [Description("Chi Đơn đặt hàng Từ Tiền mặt")]
        [CodeValue("PAYMENT_ORDER_FROM_CASH")]
        PaymentOrderFromCash = 120,

        [Description("Chi Công nợ Vào Ví chính")]
        [CodeValue("PAYMENT_DEBT_TO_MAIN_WALLET")]
        PaymentDebtToMainWallet = 121,

        [Description("Chi Công nợ Vào Ví xu")]
        [CodeValue("PAYMENT_DEBT_TO_PROMOTION_WALLET")]
        PaymentDebtToPromotionWallet = 122,

        [Description("Chi Công nợ Vào Công nợ")]
        [CodeValue("PAYMENT_DEBT_TO_DEBT")]
        PaymentDebtToDebt = 123,

        [Description("Chi Công nợ Vào Chuyển khoản")]
        [CodeValue("PAYMENT_DEBT_TO_TRANSFER")]
        PaymentDebtToTransfer = 124,

        [Description("Chi Công nợ Vào Tiền mặt")]
        [CodeValue("PAYMENT_DEBT_TO_CASH")]
        PaymentDebtToCash = 125,

        [Description("Chi Công nợ Từ Ví chính")]
        [CodeValue("PAYMENT_DEBT_FROM_MAIN_WALLET")]
        PaymentDebtFromMainWallet = 126,

        [Description("Chi Công nợ Từ Ví xu")]
        [CodeValue("PAYMENT_DEBT_FROM_PROMOTION_WALLET")]
        PaymentDebtFromPromotionWallet = 127,

        [Description("Chi Công nợ Từ Công nợ")]
        [CodeValue("PAYMENT_DEBT_FROM_DEBT")]
        PaymentDebtFromDebt = 128,

        [Description("Chi Công nợ Từ Chuyển khoản")]
        [CodeValue("PAYMENT_DEBT_FROM_TRANSFER")]
        PaymentDebtFromTransfer = 129,

        [Description("Chi Công nợ Từ Tiền mặt")]
        [CodeValue("PAYMENT_DEBT_FROM_CASH")]
        PaymentDebtFromCash = 130,

        [Description("Chi Ví tiền Vào Ví chính")]
        [CodeValue("PAYMENT_WALLET_TO_MAIN_WALLET")]
        PaymentWalletToMainWallet = 131,

        [Description("Chi Ví tiền Vào Ví xu")]
        [CodeValue("PAYMENT_WALLET_TO_PROMOTION_WALLET")]
        PaymentWalletToPromotionWallet = 132,

        [Description("Chi Ví tiền Vào Công nợ")]
        [CodeValue("PAYMENT_WALLET_TO_DEBT")]
        PaymentWalletToDebt = 133,

        [Description("Chi Ví tiền Vào Chuyển khoản")]
        [CodeValue("PAYMENT_WALLET_TO_TRANSFER")]
        PaymentWalletToTransfer = 134,

        [Description("Chi Ví tiền Vào Tiền mặt")]
        [CodeValue("PAYMENT_WALLET_TO_CASH")]
        PaymentWalletToCash = 135,

        [Description("Chi Ví tiền Từ Ví chính")]
        [CodeValue("PAYMENT_WALLET_FROM_MAIN_WALLET")]
        PaymentWalletFromMainWallet = 136,

        [Description("Chi Ví tiền Từ Ví xu")]
        [CodeValue("PAYMENT_WALLET_FROM_PROMOTION_WALLET")]
        PaymentWalletFromPromotionWallet = 137,

        [Description("Chi Ví tiền Từ Công nợ")]
        [CodeValue("PAYMENT_WALLET_FROM_DEBT")]
        PaymentWalletFromDebt = 138,

        [Description("Chi Ví tiền Từ Chuyển khoản")]
        [CodeValue("PAYMENT_WALLET_FROM_TRANSFER")]
        PaymentWalletFromTransfer = 139,

        [Description("Chi Ví tiền Từ Tiền mặt")]
        [CodeValue("PAYMENT_WALLET_FROM_CASH")]
        PaymentWalletFromCash = 140
    }
}
