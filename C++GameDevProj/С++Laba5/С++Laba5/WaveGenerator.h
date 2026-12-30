#pragma once
#include"Enemy.h"
#include"Goblin.h"
#include"Slime.h"
#include"Ent.h"
#include"Settings.h"
#include<string>
#include<memory>
#include<stdexcept>
#include<list>
#include<vector>

class WaveGenerator {
private:

    static std::unique_ptr<Enemy> createEnemy(const std::string& type, double speed, int damage);

    static std::unique_ptr<Enemy> CreateByTaken(const std::string& t);

public:
    WaveGenerator() = default;

    std::vector<std::unique_ptr<Enemy>> generateWave(const std::string& wave_description) const;

    std::list<std::vector<std::unique_ptr<Enemy>>> generateWaves(std::initializer_list<std::string> wave_t) const;

    std::list<std::vector<std::unique_ptr<Enemy>>> generateDefaultWaves() const;
};

