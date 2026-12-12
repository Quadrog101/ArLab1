# Лабораторная №1 по AR — противогаз

[Открыть демо на телефоне](https://quadrog101.github.io/GasMask-Lab1/) · [Условие лабораторной](https://edu-mmcs.sfedu.ru/mod/assign/view.php?id=24799)

Разрешите браузеру доступ к камере и посмотрите в неё. Наклоните голову, выйдите из кадра и вернитесь. Противогаз следует за лицом, исчезает при потере лица и появляется снова, когда камера его видит.

## Как работает маска

В основе приложения лежит [пример Face Tracking от Qualium Systems](https://qualium-systems-ltd.github.io/WebXR-for-WebGL-Documentation/#face-recognition). В браузере MediaPipe находит характерные точки лица. MindAR определяет положение и поворот головы, а плагин передаёт эти данные в Unity.

В [сцене Unity](Assets/Lab1/gas-mask.unity) спрайт [противогаза](Assets/MaskImages/gas-mask.png) привязан к объекту `FaceMesh`. При подготовке сцены центр между глазами задаёт положение спрайта, а расстояние между глазами определяет его размер. Сама сетка лица скрыта. Во время работы спрайт двигается вместе с ней.

## Локальный запуск

В папке `docs` лежит готовая сборка Unity WebGL. Для запуска нужны браузер с камерой и интернет для загрузки MediaPipe Face Mesh с jsDelivr. Запустите сервер из корня проекта и откройте [localhost](http://127.0.0.1:8080/).

```sh
python -m http.server 8080 --bind 127.0.0.1 --directory docs
```

## Подготовка проекта

1. Установите Unity **6000.4.11f1** и Web Build Support.
2. Добавьте [WebXR Plugin от Qualium Systems](https://assetstore.unity.com/packages/tools/utilities/webxr-plugin-241842) в My Assets. Пакет версии 1.0 устанавливается отдельно. Откройте проект и импортируйте его через Window → Package Manager → My Assets. Если Unity предложит Safe Mode из-за отсутствующего типа `FaceTrackController`, выберите Ignore и завершите импорт до открытия сцен.
3. Для совместимости с Unity 6 откройте `Assets/Qualium-Systems/WebXRPlugin/Plugins/WebGL/JS_Bridge.jslib`. Перед свойством `LoadScene` добавьте строку `LoadScene__deps: ['malloc', 'free'],`. В начало тела функции `LoadScene` добавьте две строки, чтобы страница могла передавать данные трекера в Unity.

   ```js
   Module['_malloc'] = _malloc;
   Module['_free'] = _free;
   ```

4. Для размещения в подпапках откройте `WebGLTemplates/AR-Renderer/index.html` внутри папки плагина или в `Assets`, если шаблон уже перемещён. Укажите относительный путь по умолчанию в теге `base`.

   ```html
   <base href="{{{ BASE_HREF ? '/' + BASE_HREF : './' }}}"/>
   ```

## Сборка

Закройте редактор. В PowerShell укажите путь к установленной Unity и выполните команду из корня проекта.

```powershell
$unity = 'D:\Unity\6000.4.11f1\Editor\Unity.exe'
& $unity -batchmode -nographics -quit -buildTarget WebGL -projectPath "$PWD" -executeMethod FaceTrackingBuild.BuildMasks -logFile "$PWD\build.log" | Out-Host
```

Результат появится в `Builds/gas-mask/`. GitHub Pages публикует содержимое `docs` из ветки `main`. Для обновления скопируйте туда файлы веб-приложения, сохранив `.nojekyll`. Исходники плагина устанавливаются отдельно из Unity Asset Store.

Рисунок адаптирован в ImageGen на основе [Horror gas mask от liftarn](https://openclipart.org/detail/349040/horror-gas-mask).
