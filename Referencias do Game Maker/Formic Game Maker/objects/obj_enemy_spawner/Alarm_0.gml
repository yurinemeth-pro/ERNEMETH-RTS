for (var i = 0; i < wave_size; i++)
{
    var spawn_x = x;
    var spawn_y = y;

    // Criamos o inimigo e guardamos a referência dele na variável _inst
    var _inst = instance_create_layer(spawn_x, spawn_y, "Instances", obj_enemy_worker);
    
    // Dizemos ao inimigo que este spawner (id) é o "pai" dele
    _inst.meu_spawner = id;
}

alarm[0] = time_between_waves;
