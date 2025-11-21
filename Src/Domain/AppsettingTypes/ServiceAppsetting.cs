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

            if (Email == null) throw new ArgumentNullException(nameof(Email));
            if (Email.Host.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Email.Host));
            if (Email.Port.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Email.Port));
            if (Email.EmailAddress.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Email.EmailAddress));
            if (Email.Password.IsNullOrEmpty()) throw new ArgumentNullException(nameof(Email.Password));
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

        public EmailServiceAppsetting Email { get; set; }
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
}