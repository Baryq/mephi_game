# Материалы

Текстуры цвета и нормалей получены с Poly Haven под лицензией CC0.

- [Concrete](https://polyhaven.com/a/concrete)
- [Concrete Floor 01](https://polyhaven.com/a/concrete_floor_01)
- [Wooden Floor 01](https://polyhaven.com/a/wooden_floor_01)
- [Beige Wall 001](https://polyhaven.com/a/beige_wall_001)
- [Painted Plaster Wall](https://polyhaven.com/a/painted_plaster_wall)
- [White Oak Veneer](https://polyhaven.com/a/white_oak_veneer)
- [Dirty Carpet](https://polyhaven.com/a/dirty_carpet)

Для пола корпуса Б используется также смягчённая по контрасту версия цвета Dirty Carpet.

Предметы и персонажи созданы в Blender, мебель строится программно в Unity.

Планы и кадры экскурсии предоставлены автором проекта и используются как визуальные ориентиры. Для экспозиции на четвёртом этаже Г в игру включены десять предоставленных снимков кампуса (Gallery0–Gallery9). По порядку это виды 34 сверху, 34 справа, 36 сверху справа, 36 сверху, 37 справа, 38, 27, 10 справа, 34 снизу и 5 сзади.

Для объёмных стендов в корпусе 50 использована предоставленная автором фотография 8-50к.jpg. Фрагменты снимка отображаются на гранях кубиков и на стенде карьерного портала из текстуры Exhibit50_color.jpg.

## Интерфейс и экипировка

[IBM Plex Sans](https://github.com/IBM/plex) и [IBM Plex Mono](https://github.com/google/fonts/tree/main/ofl/ibmplexmono) используются по лицензии SIL Open Font License 1.1. Копия лицензии входит в сборку в [StreamingAssets](../Assets/StreamingAssets/IBM-Plex-OFL.txt).

Пиктограммы и маски интерфейса создаёт `Art/generate_instruments.py`. Объекты, текстуры экипировки и изображения для инвентаря создаются скриптами в `Art/Props`. Лица и одежда патрульных создаются в `Art/Characters`. Для материалов `night_*` в `Art/generate_night_surfaces.py` использованы собственные процедурные узоры по фотографиям кампуса. Скриптам генерации текстур нужны Pillow и NumPy.
