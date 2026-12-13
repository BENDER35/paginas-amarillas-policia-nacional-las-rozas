# Gida didaktikoa — Las Rozas de Madridko Polizia Nazionalaren Orri Horiak

> Norentzat: ordenagailua erabiltzen dakien eta, urratsez urrats, bi
> hizkuntzatan (Java Linuxerako eta C#/.NET Windows-erako) idatzitako
> bilatzaile-programa sinple bat nola funtzionatzen duen **datu
> berberekin** ulertu nahi duenarentzat. Ez duzu programatzen jakin behar
> 1–3 kapituluak jarraitzeko.

## 1. Arazoa, hizkera arruntean

«Las Rozas de Madridko Atzerritarrak bulegoaren telefonoa behar dut», «non dago
komisaria?» edo «salaketa bat jarri nahi dut». Irtenbidea ez da 28 kontaktu
buruz ikastea: taula batean (CSV batean) gordetzea da, eta programa batek
irakurtzea eta galderei erantzutea. Hori da, hain zuzen ere, proiektu hau:
**Las Rozas de Madridko Polizia Nazionalaren Orri Horien** bilatzaile bat.

Kontuan hartu bereizketa hau: **Polizia Nazionala** estatu-mailako
gorputza da (komisariak, NAN/pasaportea, atzerritarrak, salaketak).
**Las Rozas de Madridko Udal Polizia** beste zerbitzu bat da, udalarena. Programa
hau lehenengoarentzako baino ez da.

## 2. Datuak: 10 zutabeko taula

`datos/contactos.csv` testu xumea da, `;` bereizgailuarekin (puntu eta
koma, helbideek koma dutelako). Lerro bakoitza kontaktu bat da:

```
id;tipo;nombre;cargo_area;telefono;email;direccion;horario;notas;fuente
S01;servicio;Policía Nacional en Las Rozas de Madrid (consultar dependencia en el localizador oficial) (sede principal);Atención al Ciudadano - Comisaría;091;;Las Rozas de Madrid (sin dirección local verificada: consultar localizador oficial)|Las Rozas de Madrid (Las Rozas de Madrid);;Dirección y teléfono según el listado oficial de dependencias de la Policía Nacional (sede electrónica, dependencias tipo 1), consultado el 2026-12-12. Sin dirección ni teléfono locales verificados en las fuentes consultadas el 2026-12-12: no se inventan. Consulta el localizador oficial y, ante una urgencia, llama al 091 o al 112. Verifica el horario y los trámites en la sede oficial antes de acudir;https://sede.policia.gob.es/portalCiudadano/_es/dependencias_localizador_accesible_servicios.php?tipod=1
```

- `tipo` = `servicio` (20 zerbitzu/bulego: komisaria, NAN, atzerritarrak,
  lineako salaketak, 091, 112…) edo `persona` (8 erreferentziazko pertsona).
- Azken zutabea, `fuente`, datua atera den URLa da. Iturririk gabeko datuak
  isil-isilik iraungitzen dira; iturriarekin, beti egiaztatu daiteke.

**Erreferentziazko pertsonak karguaren arabera doaz, eta nahita da.**
Kontsultatutako iturri publikoek (sede.policia.gob.es eta Polizia Nazionalaren
webgune ofizialek) bulego bakoitzaren helbidea eta telefonoak ematen
dituzte, baina **ez dute argitaratzen** nor den arduraduna. «Buruzagi
falani» bat asmatzea datu faltsu bat sortzea litzateke, eta laguntza behar
duen norbaiten denbora galeraz dezake. Horregatik `P01`–`P08` ilarek,
adibidez, «Atzerritarrak bulegoko arduraduna» diote, telefonorekin, eta
datuen balidatzaileak `persona` motako ilara batek ere izenik asmatzen
ez duela egiaztatzen du. Iturri ofizial batek izen bat argitaratuko balu,
gehitu ezazu zeu ilara berri gisa (`P09`), kargu, telefono eta iturriaren
URLa jarriz.

**Taula honen iturriak** (2026-12-12ean kontsultatuta, ilara bakoitzak berea darama):
[sede.policia.gob.es (listado oficial de dependencias, tipod=1)](https://sede.policia.gob.es/portalCiudadano/_es/dependencias_localizador_accesible_servicios.php?tipod=1)
oharra (6. bertsioa, 2026-12-12) helbidearentzat eta tokiko telefonoentzat —
Las Rozas de Madrid (consultar localizador oficial); komisaria 091; NAN/Pasaportea 091;
Atzerritarrak 091; Gonbidapen-gutunak 091— eta webgune
ofizialak: [policia.es](https://www.policia.es/),
[sede.policia.gob.es](https://sede.policia.gob.es/portalCiudadano/_es/index.php)
(egoitza elektronikoa, bulegoen bilatzailea, hitzordua),
[denuncias.policia.es](https://denuncias.policia.es/) eta
[administracion.gob.es](https://administracion.gob.es/) (112, 060, 016).

**1. ariketa.** Ireki CSVa testu-editore batekin. Aldatu telefono bat
fiktizio batera, gorde, exekutatu bilatzailea eta egiaztatu aldaketa
aurkitzen duela *ezertaurreko konpilatu gabe*. Hori da datuak eta programa
bereiztearen abantaila.

## 3. Bilatzailearen ideia: normalizatu

«rozas» bilatzeak «Las Rozas de Madrid» aurkitu behar du, eta «extranjeria»k
«Extranjería». Horregatik, alderatu aurretik, bi programek testua
minuskuletara bihurtzen dute eta azentuak kentzen dizkiote
(*normalizazioa*):

- Java: `Normalizer` + `\p{Mn}` markak kenduta (ikus `Buscador.java`).
- C#: `Normalize(FormD)` + `NonSpacingMark` baztertuta (ikus `Buscador.cs`).

Bilaketa «AND» da: `cartas invitacion` idazten baduzu, fitxak bi hitzak
eduki behar ditu. Hitz bakar batekin nahikoa da kasu gehienetan.

**2. ariketa.** Probatu bi programetan: `rozas`, `MÓSTOLES`, `Las Rozas de Madrid`,
eta alderatu. Gero probatu `xyzzy`: emaitzarik ez eta 2 irteera-kodea.

## 4. Proiektuaren mapa (2 programa, taula 1)

```
datos/contactos.csv          ← datu-iturri BAKARRA (28 ilara)
linux-java/src/.../          Contacto, Buscador, Datos, Idioma, Main  (Java)
windows-dotnet/.../*.cs      Contacto, Buscador, Datos, Idioma, Program, Pruebas (C#)
herramientas/                balidatzailea eta JSON sortzailea (Python)
```

Java/C# bikote bakoitzak gauza bera egiten du logika berarekin, bi
hizkuntzak kasu erreal batean alderatzen ikasteko. Baliokidetza-taula:

| Kontzeptua | Java | C# / .NET |
|---|---|---|
| Fitxa aldaezina | `record Contacto(...)` | `record Contacto(...)` |
| Azentuak kentzea | `Normalizer` NFD + `\p{Mn}` | `Normalize(FormD)` + `NonSpacingMark` |
| UTF-8 lerroak irakurtzea | `Files.readAllLines(..., UTF_8)` | `File.ReadAllLines(..., UTF8)` |
| Sarrera-puntua | `Main.main(String[])` | `Program.Main(string[])` |
| Kodearekin irtetea | `System.exit(n)` | `return n` `Main`en |
| Modu interaktiboa | `Scanner` | `Console.ReadLine()` |

**3. ariketa.** Ireki `Buscador.java` eta `Buscador.cs` elkarren ondoan.
Azpimarratu mentalki bi normalizazioak dauden lekuak. 6 lerro hizkuntza
bakoitzean: kontzeptu bera da, liburutegiak aldatzen dira.

## 5. Konpilatu eta exekutatu

### Linux (Java)

```bash
cd linux-java && ./compilar.sh        # javac --release 17 + jar (Mavenik eta internetik gabe)
./ejecutar.sh --buscar rozas        # edo zuzenean: java -jar buscador.jar --buscar rozas
python3 ../herramientas/validar-datos.py   # taula balidatu aldaketa argitaratu aurretik
```

`.jar`ak `contactos.csv` `datos/`, `../datos/` karpetetan edo `--datos`
aukerarekin bilatzen du. `pom.xml` bat ere badago Maven nahiago baduzu
(`mvn package`).

### Windows (.NET)

PowerShell edo CMDn, `windows-dotnet\` barruan:

```bat
probar-windows.bat      REM proba automatikoak
compilar-windows.bat    REM publish\BuscadorPolNacLas.exe sortzen du
ejecutar-windows.bat --buscar extranjeria
```

`.exe`a kontsolakoa da, Linuxen bezala: sintaxi bera erabiliko duzu
`--buscar`, `--listar`, `--tipo servicio|persona`, `--idioma es|en|eu|ast`.
.NET 10 bakarrik baduzu instalatuta, proiektuak (net8.0 + `RollForward`)
berdin funtzionatzen du; Windows arrunt batean .NET 8 runtimea nahikoa da.

## 6. Probak: segurtasun-sarea

`probar-todo.sh` (Linux/macOS) edo `.bat`ak (Windows) bateria bera
exekutatzen dute bi programetan: ≥24 kontaktu kargatzea, «rozas»k
komisaria aurkitzea, azenturik gabeko «extranjeria»k arduraduna aurkitzea
(persona), telefonoz bilatzea (091), motaren araberako iragazkia,
lau interfazeko hizkuntzak, CSVra esportatzea eta 0/1/2 irteera-kodeak.

**4. ariketa.** Apurtu zerbait nahita (ezabatu zelai bat CSVko ilara
batetik) eta exekutatu `python3 herramientas/validar-datos.py`: mezu
argi batekin huts egin behar du. Gero konpondu. *Apurtu → errorea ikusi →
konpondu* begizta hori da programatzea. (Kontu: `;` bat ezabatzean zutabe
bat galtzen da; lerro bakoitzak zehazki 9 bereizgailu behar ditu.)

**5. ariketa.** Gehitu **zure** erreferentziazko kontaktu bat (adibidez,
deitu ohi duzun txanda): kopiatu ilara bat id berri batekin (`P09`,
`persona` mota, zure kargua eta «agenda pertsonala» iturri gisa),
balidatu, sortu JSONa berriro eta bilatu zure terminoa azenturik gabe.
Datu berri bat argitaratu duzu… berriro konpilatu gabe.

## 7. Interfazeko hizkuntzak

`--idioma en` aukerak programaren testuak (laguntza, abisuak) ingelesera,
euskarara (`eu`) edo asturierara/bablera (`ast`) aldatzen ditu. Izena eta
kargu ofizialak **ez** dira itzultzen: «Oficina de Extranjería» izendapen
ofiziala da, eta itzultzeak datu faltsu bat sortuko luke. Ikusi
[README.eu.md](README.eu.md) edo [README.ast.md](README.ast.md)
dokumentazioa hizkuntza horietan.

## 8. Ohiko arazoak (eta konponbidea)

| Sintoma | Balizko arrazoia | Konponbidea |
|---|---|---|
| `No se encuentra contactos.csv` | Proiektuaren karpetatik kanpo exekutatu duzu | Exekutatu erroaren edo `linux-java/`tik, edo pasa `--datos ../datos/contactos.csv` |
| `Fila N con X campos (se esperaban 10)` | `;` bat ahaztu duzu (zelai hutsak ere bere `;`a behar du) | Lerro bakoitzak zehazki 9 `;` ditu. Adibidez, S14k posta, helbidea eta ordutegia hutsik ditu: `016;;;;Oharrak...` |
| `â€¦` edo azentu arraroak | CSVa beste kodifikazio batean gorde da | Gorde **UTF-8**an; bi programek UTF-8 irakurtzen dute |
| Windowsen, «dotnet no se reconoce» | SDK falta da | Instalatu .NET 8 LTS https://dotnet.microsoft.com/download helbidetik |
| «extranjeria»k ez du ezer aurkitzen | Kontsultan gehiegizko karaktereak, adib. `extranjería,` | Kendu puntuazioa: bilaketa hitzez hitz da |
| Java: `javac` ez da aurkitzen | JDK instalatu gabe (runtimea bakarrik) | `sudo apt install default-jdk` (Debian/Ubuntu) edo ohiko pakete-kudeatzailea |

## 9. Ikasten jarraitzeko

1. Esportatu (`--exportar resultado.csv`) eta ireki emaitza kalkulu-orri batean.
2. Gehitu `--campo telefono` aukera bat, telefono-zelaian bakarrik bila dezan.
3. Bihurtu modu interaktiboa leiho grafiko txiki batean (Swing Javan,
   WPF/WinForms .NETen), `Buscador` bere horretan berrerabiliz.
4. Argitaratu aldaketak bi urruneko kopietan: ikusi [MIRROR.md](MIRROR.md).

*Datuak 2026-12-12ean kontsultatuta sede.policia.gob.es-eko zerrenda ofizialean (listado oficial de dependencias, tipod=1)
eta policia.es / sede.policia.gob.es / denuncias.policia.es webguneetan.
Proiektu independentea, Polizia Nazionalarekin eta Las Rozas de Madridko Udalarekin
inongo loturarik gabe. Erabili aurretik beti egiaztatu datua iturrian.*
