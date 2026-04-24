using System;
using System.Web;
using Serilog;

namespace WebFormsRefactoring.Web
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Configuração do Serilog
            // Ele gravará arquivos físicos rotativos diários dentro da pasta logs do servidor
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(Server.MapPath("~/logs/erros_.txt"), rollingInterval: RollingInterval.Day)
                .CreateLogger();

            Log.Information("Aplicação iniciada com sucesso. Serilog ativado.");
        }

        protected void Application_End(object sender, EventArgs e)
        {
            Log.Information("Aplicação sendo desligada.");
            Log.CloseAndFlush();
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            // Captura erros globais não tratados que passarem pelos blocos try-catch
            Exception ex = Server.GetLastError();
            if (ex != null)
            {
                Log.Fatal(ex, "Erro global não tratado interceptado no Global.asax");
            }
        }
    }
}
