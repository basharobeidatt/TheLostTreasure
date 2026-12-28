The Lost Treasure - Level 1: Green Forest

طريقة الاستخدام في Unity
1) فك الضغط، واسحب المجلد TheLostTreasure_Level1_Assets كامل إلى Assets.
2) سكربت Editor/LostTreasureImporter.cs يضبط الصور تلقائياً (Sprite, PPU 32, Point, بدون ضغط).
   إذا ظهرت صورة مغبشة: كليك يمين على المجلد ثم Reimport.
3) لإنشاء الأنميشنز: Tools > Lost Treasure > Create Animation Clips
   (الملفات مخصصة لـ SpriteRenderer).
4) الأرضيات: أضف صور Tiles إلى Tile Palette بخلية 1x1.
5) الخلفيات: رتّبها بـ Sorting Order من 0 (السماء) إلى 4 (الأشجار) واعمل Parallax. حجمها 480x270.
6) الأزرار: Button > Transition = Sprite Swap (normal / hover / pressed). كبّرها بمضاعفات صحيحة (x3, x4).
7) btn_blank و panel_9slice للنصوص اللي بدك تكتبها بنفسك (مثلاً بالعربي).
8) صور UI/Panels للقوائم الجاهزة هي صورة واحدة كمرجع أو كخلفية؛ للأزرار الفعّالة ابنِ القائمة من panel_9slice + أزرار UI/Buttons.
9) مجلد Previews للمعاينة فقط.
