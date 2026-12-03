namespace ApiDotnet.Core.Application.Help;

public sealed class GetHelp : IGetHelp
{
    public HelpInfo Execute() => new(
        "Software Engineering Labs API",
        "API de los ejercicios de Software Engineering Labs.",
        [
            new HelpEndpoint(
                "GET",
                "/help",
                "Muestra la información del servicio y los endpoints disponibles."),
            new HelpEndpoint(
                "POST",
                "/accounts",
                "Valida los datos y genera una cuenta de ejemplo sin persistencia.")
        ]);
}
