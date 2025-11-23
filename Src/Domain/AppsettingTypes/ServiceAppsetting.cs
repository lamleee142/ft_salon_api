namespace Core.Domain.AppsettingTypes
{
    public class ServiceAppsetting : BaseAppsetting
    {
        public ServiceAppsetting(IConfiguration configuration)
            : base(configuration, "Service")
        {
			if (Identity == null) throw new ArgumentNullException(nameof(Identity));
			if (Identity.Host.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Identity.Host));
			if (Identity.AccessToken.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Identity.AccessToken));

			if (Upload == null) throw new ArgumentNullException(nameof(Upload));
			if (Upload.Host.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Upload.Host));
			if (Upload.InternalAccount == null) throw new ArgumentNullException(nameof(Upload.InternalAccount));
			if (Upload.InternalAccount.UserName.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Upload.InternalAccount.UserName));
			if (Upload.InternalAccount.Password.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Upload.InternalAccount.Password));

			if (Notification == null) throw new ArgumentNullException(nameof(Notification));
			if (Notification.Host.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Notification.Host));
			if (Notification.AccessToken.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Notification.AccessToken));

			if (NganLuong == null) throw new ArgumentNullException(nameof(NganLuong));
			if (NganLuong.Vietcombank == null) throw new ArgumentNullException(nameof(NganLuong.Vietcombank));
			if (NganLuong.Vietcombank.Host.IsNullOrEmpty()) throw new ArgumentNullException(nameof(NganLuong.Vietcombank.Host));
			if (NganLuong.Vietcombank.ReturnUrl.IsNullOrEmpty()) throw new ArgumentNullException(nameof(NganLuong.Vietcombank.ReturnUrl));
			if (NganLuong.Vietcombank.CancelUrl.IsNullOrEmpty()) throw new ArgumentNullException(nameof(NganLuong.Vietcombank.CancelUrl));
			if (NganLuong.Vietcombank.NotifyUrl.IsNullOrEmpty()) throw new ArgumentNullException(nameof(NganLuong.Vietcombank.NotifyUrl));
			if (NganLuong.Vietcombank.PaymentMethodCode.IsNullOrEmpty()) throw new ArgumentNullException(nameof(NganLuong.Vietcombank.PaymentMethodCode));
			if (NganLuong.Vietcombank.BankCode.IsNullOrEmpty()) throw new ArgumentNullException(nameof(NganLuong.Vietcombank.BankCode));

			if (ZNS == null) throw new ArgumentNullException(nameof(ZNS));
			if (ZNS.Host.IsNullOrEmpty()) throw new ArgumentNullException(nameof(ZNS.Host));
			if (ZNS.AccessToken.IsNullOrEmpty()) throw new ArgumentNullException(nameof(ZNS.AccessToken));

			if (MPos == null) throw new ArgumentNullException(nameof(MPos));
			if (MPos.Host.IsNullOrEmpty()) throw new ArgumentNullException(nameof(MPos.Host));
			if (MPos.Muid.IsNullOrEmpty()) throw new ArgumentNullException(nameof(MPos.Muid));
			if (MPos.SecretKey.IsNullOrEmpty()) throw new ArgumentNullException(nameof(MPos.SecretKey));

			if (Email == null) throw new ArgumentNullException(nameof(Email));
			if (Email.Host.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Email.Host));
			if (Email.Port.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Email.Port));
			if (Email.EmailAddress.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Email.EmailAddress));
			if (Email.Password.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Email.Password));

			if (SInvoice == null) throw new ArgumentNullException(nameof(SInvoice));
			if (SInvoice.TemplateCode.IsNullOrEmpty()) throw new ArgumentNullException(nameof(SInvoice.TemplateCode));
			if (SInvoice.InvoiceSeries.IsNullOrEmpty()) throw new ArgumentNullException(nameof(SInvoice.InvoiceSeries));
		}

        /// <summary>
        /// Service Identity.
        /// </summary>
        public IdentityServiceAppsetting Identity { get; set; }

        /// <summary>
        /// Service Upload.
        /// </summary>
        public UploadServiceAppsetting Upload { get; set; }

        /// <summary>
        /// ServiceNotification.
        /// </summary>
        public NotificationServiceAppsetting Notification { get; set; }

		public NganLuongServiceAppsetting NganLuong { get; set; }

		public ZNSServiceAppsetting ZNS { get; set; }

		public MPosServiceAppsetting MPos { get; set; }

		public EmailServiceAppsetting Email { get; set; }

		public SInvoiceServiceAppsetting SInvoice { get; set; }
	}

    public class IdentityServiceAppsetting
    {
        /// <summary>
        /// Host kết nối.
        /// </summary>
        public string Host { get; set; }

        /// <summary>
        /// Access token.
        /// </summary>
        public string AccessToken { get; set; }
    }

    public class UploadServiceAppsetting
    {
        /// <summary>
        /// Host kết nối.
        /// </summary>
        public string Host { get; set; }

        /// <summary>
        /// Account.
        /// </summary>
        public InternalAccountServiceAppsetting InternalAccount { get; set; }
    }

    public class InternalAccountServiceAppsetting
    {
        /// <summary>
        /// User Name.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Password.
        /// </summary>
        public string Password { get; set; }
    }

    public class NotificationServiceAppsetting
    {
        /// <summary>
        /// Host kết nối.
        /// </summary>
        public string Host { get; set; }

        /// <summary>
        /// Access token.
        /// </summary>
        public string AccessToken { get; set; }
    }

	public class NganLuongServiceAppsetting
	{
		public VietcombankNganLuongServiceAppsetting Vietcombank { get; set; }
	}

	public class VietcombankNganLuongServiceAppsetting
	{
		/// <summary>
		/// Host kết nối.
		/// </summary>
		public string Host { get; set; }

		public string ReturnUrl { get; set; }

		public string CancelUrl { get; set; }

		public string NotifyUrl { get; set; }

		public string PaymentMethodCode { get; set; }

		public string BankCode { get; set; }
	}

	public class ZNSServiceAppsetting
	{
		/// <summary>
		/// Host kết nối.
		/// </summary>
		public string Host { get; set; }

		public string AccessToken { get; set; }
	}

	public class MPosServiceAppsetting
	{
		/// <summary>
		/// Host kết nối.
		/// </summary>
		public string Host { get; set; }

		public string SecretKey { get; set; }

		public string Muid { get; set; }
	}

	public class EmailServiceAppsetting
    {
        /// <summary>
        /// Host kết nối.
        /// </summary>
        public string Host { get; set; }

        /// <summary>
        /// Port.
        /// </summary>
        public string Port { get; set; }

        /// <summary>
        /// Email.
        /// </summary>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Password.
        /// </summary>
        public string Password { get; set; }
    }

	public class SInvoiceServiceAppsetting
	{
		public string InvoiceSeries { get; set; }

		public string TemplateCode { get; set; }
	}
}