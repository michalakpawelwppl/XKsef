using xKsef.Infrastructure.Ksef.Authentication;

if (args.FirstOrDefault() is "--verify-reference-data" or "--publish-reference-data")
{
    Environment.ExitCode = await xKsef.DevelopmentTools.ReferenceCatalogCommand.RunAsync(args);
    return;
}

if (args.FirstOrDefault() == "--sales-invoice-preflight")
{
    Environment.ExitCode = await xKsef.DevelopmentTools.SalesInvoiceMigrationInspection.RunAsync(args);
    return;
}

string nip = "1234567890"; // Przykładowy NIP testowy
string path = @"C:\KsefTest\certificate.pfx";

Directory.CreateDirectory(
    Path.GetDirectoryName(path)!);

using var certificate =
    TestCertificateGenerator.Generate(nip);

TestCertificateGenerator.Save(
    certificate,
    path,
    "HasloTylkoDoLokalnegoTestu");

Console.WriteLine($"Certyfikat: {path}");
Console.WriteLine($"Klucz prywatny: {certificate.HasPrivateKey}");
