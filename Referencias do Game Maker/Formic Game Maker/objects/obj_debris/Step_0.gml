// 1. GIRA O SPRITE (Visual de destroço girando no vácuo)
image_angle += rot_speed;

// 2. ATRITO/FRENAGEM (Faz o pedaço parar de voar suavemente)
speed *= 0.94;

// 3. FADE OUT (O pedaço vai ficando transparente até sumir)
image_alpha -= 0.02;

// 4. SEGURANÇA: Destrói se ficar invisível
if (image_alpha <= 0) {
    instance_destroy();
}
