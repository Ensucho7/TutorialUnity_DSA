# Tutorial Unity 3D - DSA

He seguit els [tutorials d'Unity](https://www.youtube.com/playlist?list=PLGUw8UNswJEOv8c5ZcoHarbON6mIEUFBC) per fer un joc en primera persona. He fet servir els models i els efectes de partícules que hi ha a la descripció dels vídeos.

## Com ho executo

Obro el projecte amb Unity Hub (versió 6000.6.4f1), obro l'escena `Assets/Scenes/SampleScene.unity` i li dono al Play.

Em moc amb WASD, miro amb el ratolí i salto amb l'espai. Per interactuar amb els objectes m'hi acosto i premo la E.

## Com ho provo

A l'esquerra hi ha dos cubs. El vermell em treu 20 punts de vida i el verd me'n recupera 20. Si em queda menys de 30 de vida, la pantalla es queda vermella pels costats.

Amb el cub blanc canvio el color de les portes. Agafo el rifle de la taula amb la E i obro la porta amb el teclat que hi ha a la paret. Amb el botó dret del ratolí apunto i amb l'esquerre disparo.

Els enemics segueixen una ruta i quan em veuen em disparen. Si m'amago, em busquen a l'últim lloc on m'han vist i després tornen a patrullar.

## Integració d'Unity amb REST

He fet servir el mateix [rest-example](https://github.com/EETAC-ENTEL-DSA/rest-example) que a la pràctica d'Android.

1. Obro el `rest-example` amb IntelliJ i executo el `Main` amb Java 8. Deixo el servidor en marxa.
2. Comprovo que em surten les cançons a [http://localhost:8080/dsaApp/tracks/](http://localhost:8080/dsaApp/tracks/).
3. Li dono al Play a la mateixa escena del tutorial. M'acosto a la pantalla que hi ha a l'esquerra del teclat de la porta, la miro i premo la E.

He fet el `Computer` com el `Keypad`, els dos hereten d'`Interactable`. Quan premo la E faig un GET amb `UnityWebRequest` i a la pantalla em surt el títol i el cantant de cada cançó.

Per provar-ho afegeixo una cançó des de l'app d'Android i torno a prémer la E a Unity. Em surt la cançó nova sense haver de tornar a donar-li al Play.
