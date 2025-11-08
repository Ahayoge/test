namespace InpadStoreServer.Domain.Email.Constants;

public static class EmailBody
{
    public static string Verification(string name, string url)
    {
        return @$"
                <p>Здравствуйте, {name}</p>
                <p>Спасибо за регистрацию на нашем сервисе. Для завершения настройки вашей учетной записи, пожалуйста, подтвердите свой адрес электронной почты.</p>
                <p>Для активации учетной записи, пожалуйста, перейдите по следующей ссылке:</p>
                <a href={url}>Подтверждение учетной записи</a>
                <p>Если вы не регистрировались на нашем сервисе, просто проигнорируйте это письмо.</p>
                <p>Если у вас возникнут какие-либо вопросы или проблемы, пожалуйста, свяжитесь с нашей службой поддержки по адресу <a href=""mailto:info@inpad.store"">info@inpad.store</a></p>
                <br/>
                <p>С уважением, Команда <b>PowerBuild</b></p>";
    }

    public static string PasswordReset(string name, string url)
    {
        return @$"
                <p>Уважаемый(ая) {name},</p>
                <p>Мы получили запрос на восстановление пароля для вашей учетной записи. Если вы не запрашивали восстановление пароля, пожалуйста, проигнорируйте это письмо.</p>
                <p>Для восстановления пароля, пожалуйста, перейдите по следующей ссылке:</p>
                <a href={url}>Ссылка для восстановления пароля</a>
                <p>Эта ссылка действительна в течении 24 часов. После истечения этого времени вам потребуется запросить новую ссылку для восстановления пароля.</p>
                <p>Если у вас возникнут какие-либо вопросы или проблемы, пожалуйста, свяжитесь с нашей службой поддержки по адресу <a href=""mailto:info@inpad.store"">info@inpad.store</a></p>
                <p>С уважением, Команда <b>PowerBuild</b></p>";
    }

    public static string SuccessRegistration(string name, string url)
    {
        return $@"
                <p>Здравствуйте, {name}!</p>
                <p>Подзравляем вас с успешной регистрации на нашем сервисе. Мы рады сообщить, что для вас активирована лицензия с ограниченным доступом: <b>Триал - 7 дней</b></p>
                <p>Чтобы начать пользоваться лицензией, перейдите на главную страницу сервиса по ссылке ниже</p>
                <a href={url}>Ссылка на главную страницу</a>
                <p>Если у вас возникнут какие-либо вопросы или проблемы, пожалуйста, свяжитесь с нашей службой поддержки по адресу <a href=""mailto:info@inpad.store"">info@inpad.store</a></p>
                <p>С уважением, Команда <b>PowerBuild</b></p>";
    }

    public static string LicenseProvision(string name, string url, string licenseName)
    {
        return $@"
                <p>Здравствуйте, {name}!</p>
                <p>Мы рады сообщить, что для вас активирована лицезния: <b>{licenseName}</b></p>
                <p>Чтобы начать пользоваться лицензией, перейдите на главную страницу сервиса по ссылке ниже</p>
                <a href={url}>Ссылка на главную страницу</a>
                <p>Если у вас возникнут какие-либо вопросы или проблемы, пожалуйста, свяжитесь с нашей службой поддержки по адресу <a href=""mailto:info@inpad.store"">info@inpad.store</a></p>
                <p>С уважением, Команда <b>PowerBuild</b></p>";
    }

    public static string LicenseDeactivate(string name, string licenseName)
    {
        return $@"
                <p>Здравствуйте, {name}!</p>
                <p>Ваша лицензия: <b>{licenseName}</b>, к сожалению была аннулирована. На данный момент вы не сможете пользоваться нашим сервисом</p>
                <p>Чтобы приобрести новую лицензию, пожалуйста, свяжитесь с нашей службой поддержки <a href=""mailto:info@inpad.store"">info@inpad.store</a></p>
                <p>С уважением, Команда <b>PowerBuild</b></p>";
    }

    public static string LeadsMessage(LeadsModel model)
    {
        const string landingUrl = "https://power.inpad.store/powerbuild";

        return $@"
                <p>Добрый день!</p>
                <p>На главной странице <a href={landingUrl}> сайта </a> была оставлена заявка от пользователя:</p>
                <ul>
                    <li><strong>ФИО:</strong> {model.FullName}</li>
                    <li><strong>Телефон:</strong> {model.PhoneNumber}</li>
                    <li><strong>Email:</strong> {model.Email}</li>
                </ul>
                <p>Просим связаться с клиентом в ближайшее время и предоставить необходимую информацию.</p>
                <p>С уважением, Команда <b>PowerBuild</b></p>";
    }
}