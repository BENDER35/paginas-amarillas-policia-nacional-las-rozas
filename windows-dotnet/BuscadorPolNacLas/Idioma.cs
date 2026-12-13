namespace BuscadorPolNacLas;

/// <summary>
/// Textos de la interfaz en español, inglés, euskera y asturiano (bable).
/// Los datos (denominaciones oficiales y cargos) permanecen en castellano.
/// Misma tabla que Idioma.java: las dos versiones se comportan igual.
/// </summary>
public sealed class Idioma
{
    private readonly Dictionary<string, string> _t;
    public string Codigo { get; }
    private Idioma(string codigo, Dictionary<string, string> t) { Codigo = codigo; _t = t; }
    public string Get(string clave) => _t.TryGetValue(clave, out var v) ? v : clave;

    public static Idioma De(string? codigo) => codigo?.ToLowerInvariant() switch
    {
        "en" or "english" => new Idioma("en", En),
        "eu" or "euskera" or "basque" => new Idioma("eu", Eu),
        "ast" or "bable" or "asturiano" or "asturian" => new Idioma("ast", Ast),
        _ => new Idioma("es", Es),
    };

    private static readonly Dictionary<string, string> Es = new()
    {
        ["titulo"] = "Páginas Amarillas de la Policía Nacional de Las Rozas de Madrid",
        ["fuente"] = "Fuentes: listado oficial de dependencias policiales (sede.policia.gob.es, tipod=1) y webs oficiales policia.es / sede.policia.gob.es / denuncias.policia.es (consultado 2026-12-12). Comprueba siempre el dato en la fuente antes de usarlo.",
        ["resultados"] = "resultados",
        ["sinResultados"] = "Sin resultados para esa búsqueda. Prueba con menos palabras o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribe un término (ej: rozas, extranjeria, dni, 091), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportado a",
        ["cargados"] = "contactos cargados",
        ["uso"] = """
            Uso:
              BuscadorPolNacLas.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorPolNacLas.exe --listar [--tipo servicio|persona]
              BuscadorPolNacLas.exe --buscar <texto...> [--tipo servicio|persona]
              BuscadorPolNacLas.exe --exportar <fichero.csv> [consulta...]
              BuscadorPolNacLas.exe --pruebas     (pruebas automáticas)
              BuscadorPolNacLas.exe --ayuda
            Sin argumentos arranca el modo interactivo. La búsqueda ignora
            acentos y mayúsculas: «rozas» encuentra a «Las Rozas de Madrid» y
            «extranjeria» encuentra a «Extranjería».
            """,
    };

    private static readonly Dictionary<string, string> En = new()
    {
        ["titulo"] = "Yellow Pages of the National Police of Las Rozas de Madrid",
        ["fuente"] = "Sources: official list of police stations (sede.policia.gob.es, tipod=1) and the official sites policia.es / sede.policia.gob.es / denuncias.policia.es (checked 2026-12-12). Always verify the data at the source before use.",
        ["resultados"] = "results",
        ["sinResultados"] = "No results for that search. Try fewer words or --listar.",
        ["prompt"] = "search> ",
        ["ayudaInter"] = "Type a term (e.g. rozas, extranjeria, dni, 091), 'listar', 'servicios', 'personas', 'ayuda' or 'salir'.",
        ["exportado"] = "Exported to",
        ["cargados"] = "contacts loaded",
        ["uso"] = """
            Usage:
              BuscadorPolNacLas.exe [--idioma es|en|eu|ast] [--datos path\contactos.csv]
              BuscadorPolNacLas.exe --listar [--tipo servicio|persona]
              BuscadorPolNacLas.exe --buscar <text...> [--tipo servicio|persona]
              BuscadorPolNacLas.exe --exportar <file.csv> [query...]
              BuscadorPolNacLas.exe --pruebas     (automated tests)
              BuscadorPolNacLas.exe --ayuda
            With no arguments it starts interactive mode. Search ignores
            accents and case: "rozas" finds "Las Rozas de Madrid" and
            "extranjeria" finds "Extranjería".
            """,
    };

    private static readonly Dictionary<string, string> Eu = new()
    {
        ["titulo"] = "Las Rozas de Madridko Polizia Nazionalaren Orri Horiak",
        ["fuente"] = "Iturriak: Polizia Nazionalaren mendekotasunen zerrenda ofiziala (sede.policia.gob.es, tipod=1) eta policia.es / sede.policia.gob.es / denuncias.policia.es webgune ofizialak (2026-12-12ean kontsultatuta). Erabili aurretik beti egiaztatu datua iturrian.",
        ["resultados"] = "emaitza",
        ["sinResultados"] = "Ez dago emaitzarik bilaketa horretarako. Saiatu hitz gutxiagorekin edo --listar aukerarekin.",
        ["prompt"] = "bilatu> ",
        ["ayudaInter"] = "Idatzi termino bat (adib. rozas, extranjeria, dni, 091), 'listar', 'servicios', 'personas', 'ayuda' edo 'salir'.",
        ["exportado"] = "Esportatua hona",
        ["cargados"] = "kontaktu kargatuak",
        ["uso"] = """
            Erabilera:
              BuscadorPolNacLas.exe [--idioma es|en|eu|ast] [--datos bidea\contactos.csv]
              BuscadorPolNacLas.exe --listar [--tipo servicio|persona]
              BuscadorPolNacLas.exe --buscar <testua...> [--tipo servicio|persona]
              BuscadorPolNacLas.exe --exportar <fitxategia.csv> [kontsulta...]
              BuscadorPolNacLas.exe --pruebas     (proba automatikoak)
              BuscadorPolNacLas.exe --ayuda
            Argumenturik gabe modu interaktiboa irekitzen da. Bilaketak
            azentuak eta maiuskulak alde batera uzten ditu: «rozas»
            hitzak «Las Rozas de Madrid» aurkitzen du.
            """,
    };

    private static readonly Dictionary<string, string> Ast = new()
    {
        ["titulo"] = "Páxines Marielles de la Policía Nacional de Las Rozas de Madrid",
        ["fuente"] = "Fontes: llistáu oficial de dependencies policiales (sede.policia.gob.es, tipod=1) y webs oficiales policia.es / sede.policia.gob.es / denuncias.policia.es (consultáu'l 2026-12-12). Comprueba siempre'l datu na fonte enantes d'usalu.",
        ["resultados"] = "resultaos",
        ["sinResultados"] = "Ensin resultaos pa esa busqueda. Prueba con menos pallabres o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribi un términu (ex: rozas, extranjeria, dni, 091), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportáu a",
        ["cargados"] = "contactos cargaos",
        ["uso"] = """
            Usu:
              BuscadorPolNacLas.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorPolNacLas.exe --listar [--tipo servicio|persona]
              BuscadorPolNacLas.exe --buscar <testu...> [--tipo servicio|persona]
              BuscadorPolNacLas.exe --exportar <ficheru.csv> [consulta...]
              BuscadorPolNacLas.exe --pruebas     (pruebes automátiques)
              BuscadorPolNacLas.exe --ayuda
            Ensin argumentos arranca'l mou interactivu. La busqueda
            ignora acentos y mayuscules: «rozas» atopa a «Las Rozas de Madrid».
            """,
    };
}
