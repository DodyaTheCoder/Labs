#pragma once
#include"Enemy.h"
#include<memory>
#include<vector>
#include<stdexcept>

struct IsDeadFun {
    bool operator()(const std::shared_ptr<Enemy>& enemy) const {
        return !enemy || enemy->isDead();
    }
};

class Field {
private:
    std::vector<std::shared_ptr<Enemy>> enemies_;
    double tower_position_;

public:
    explicit Field(double tower_position = Settings::base_tower_pos) : tower_position_(tower_position) {}

    void spawnWave(std::vector<std::unique_ptr<Enemy>>&& wave);

    int moveEnemiesAndDealDamage();

    void cleanupDead();

    std::shared_ptr<Enemy> getEnemyAt(int index) const;

    const std::vector<std::shared_ptr<Enemy>>& getEnemies() const;

    double getTowerPosition() const { return tower_position_; }
    bool isempty() const { return enemies_.empty(); }
    size_t size() const { return enemies_.size(); }
};

