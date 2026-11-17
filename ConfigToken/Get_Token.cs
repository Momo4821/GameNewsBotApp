using System;

namespace GameNewsBotApp.ConfigToken
{


    public class GetToken
    {

        public string token = Environment.GetEnvironmentVariable("BOT_TOKEN", EnvironmentVariableTarget.User);

    }


}
