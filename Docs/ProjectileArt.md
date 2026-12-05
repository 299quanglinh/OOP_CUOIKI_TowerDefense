# Hình đạn cartoon

Tạo bằng công cụ Imagegen tích hợp, nền PNG có alpha trong suốt.

Ảnh nằm trong `Assets/Sprites/Projectiles/`, được gán vào SpriteRenderer con của ba prefab đạn. Giữ GUID prefab và script. Ảnh gốc hướng sang phải (+X), góc xoay local của Sprite bằng 0 để khớp `Projectile.Update()`. Sorting Order = 30. Không thay đổi logic chiến đấu.

## Prompt mũi tên — ArrowProjectileCartoon.png

Single isolated horizontal arrow projectile game sprite for a colorful cartoon medieval tower defense game. Pointing exactly RIGHT along positive X axis: sharp broad triangular silver steel arrowhead at right, short golden brown wooden shaft, two cream feather fletchings at left. Side view, not diagonal, clean dark warm outline, hand-painted polished mobile game style, bold simple readable silhouette at tiny size, subtle highlights. Object centered, occupies 85% canvas width, no ground shadow, no scenery, no text, no border, no other objects. Truly transparent background. Landscape canvas.

## Prompt đạn pháo — CannonProjectileCartoon.png

Single isolated cannonball projectile sprite for colorful cartoon medieval tower defense game. Compact round dark charcoal iron cannonball with thick clean dark outline, hand-painted smooth faceted shading, small warm steel highlight at upper left, simple bold silhouette readable at tiny game size. Ball only, no fuse, no explosion, no smoke, no flame, no trail, no cast shadow, no scenery, no text, no border. Centered object fills 75% square canvas. Truly transparent background. Polished cartoon mobile game aesthetic.

## Prompt đạn băng — IceProjectileCartoon.png

Single isolated ice bolt projectile sprite for colorful cartoon medieval tower defense game. One elongated faceted cyan ice crystal pointing exactly RIGHT along positive X axis, sharp point at right and short chipped angular base on left, pale turquoise body and bright icy white highlights with dark blue outline. Side view horizontal not diagonal. Bold simple readable silhouette for tiny projectile, polished hand-painted cartoon mobile game style matching medieval wood and stone towers. Centered object fills 80% canvas width. No snowflakes, no extra shards, no particles, no smoke, no trail, no ground shadow, no scenery, no text, no border. Truly transparent background. Landscape canvas.

## Kiểm tra

- Ba PNG đều có kênh alpha với khoảng giá trị 0–255.
- Kiểm tra bản sao tạm của cả ba prefab bằng `Projectile.Update()` và mục tiêu ở ba hướng khác nhau: trục phải của Sprite hướng về mục tiêu, dot >= 0.999.
- Chưa kiểm thử toàn bộ sát thương/nổ lan/làm chậm trong trận; thay đổi lần này chỉ là hình ảnh và cấu hình renderer.
