# Лабораторная №1. AR-маска «Противогаз»

[Примерить маску в браузере](https://quadrog101.github.io/ArLab1/)

Разрешите браузеру доступ к камере и посмотрите в неё. Противогаз появляется поверх лица и повторяет повороты и наклоны головы. Если лицо пропадает из кадра, маска скрывается.

Приложение собрано в Unity WebGL. [Плагин Qualium Systems](https://qualium-systems-ltd.github.io/WebXR-for-WebGL-Documentation/#face-recognition) отслеживает лицо и передаёт его положение и поворот в Unity. В [сцене](Assets/Lab1/gas-mask.unity) изображение противогаза привязано к невидимой сетке лица. Размер маски подобран по расстоянию между глазами.

За основу рисунка взят [Horror gas mask](https://openclipart.org/detail/349040/horror-gas-mask) от liftarn.
