#include "Field.h"

void Field::spawnWave(std::vector<std::unique_ptr<Enemy>>&& wave) {
    for (auto& unique_enemy : wave) {
        if (unique_enemy) {
            enemies_.push_back(std::shared_ptr<Enemy>(std::move(unique_enemy)));
        }
    }
    wave.clear();
}

int Field::moveEnemiesAndDealDamage() {
    int total_tower_damage = 0;

    for (auto& enemy : enemies_) {
        if (!enemy || enemy->isDead()) {
            continue;
        }
        enemy->move();

        if (enemy->hasReachedTower(tower_position_)) {
            total_tower_damage += enemy->getDamage();
            enemy->kill();
        }
    }

    cleanupDead();
    return total_tower_damage;
}

void Field::cleanupDead() {
    enemies_.erase(std::remove_if(enemies_.begin(), enemies_.end(), IsDeadFun{}), enemies_.end());
}

std::shared_ptr<Enemy> Field::getEnemyAt(int index) const {
    if (index >= enemies_.size()) {
        throw std::out_of_range("враг номер " + std::to_string(index) + " не найден, цель потеряна из виду");
    }
    return enemies_[index];
}

const std::vector<std::shared_ptr<Enemy>>& Field::getEnemies() const {
    return enemies_;
}