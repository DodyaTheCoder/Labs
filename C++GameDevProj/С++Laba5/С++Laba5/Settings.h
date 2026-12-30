#pragma once
#include<list>
#include<string>

class Settings {
public:
	static inline int enemy_max_hp = 3;

	static inline std::initializer_list<std::string> base_waves = {
            "goblin:3spd:1dmg;slime:2spd:2dmg",
            "slime:2spd:2dmg;goblin:4spd:1dmg;ent:1spd:8dmg",
            "ent:1spd:8dmg;goblin:5spd:2dmg;slime:3spd:3dmg"
    };

    static inline double base_tower_pos = 20.0;
    static inline int base_tower_hp = 10;
    static inline double base_tower_area_rad = 4.0;
};