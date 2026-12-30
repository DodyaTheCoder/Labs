#include "Enemy.h"

void Enemy::move() {
    posiiton_ += getEffectiveSpeed();
}

bool Enemy::hasReachedTower(double tower_pos) const {
    return posiiton_ >= tower_pos;
}

void Enemy::takeDamage(int amount) {
    hp_ = std::max(0, hp_ - amount);
}

void Enemy::kill() {
    hp_ = 0;
}

void Enemy::applyElementalHit(Element attack_element) {
    if (getWeakness() != attack_element || isDead()) {
        return;
    }
    if (weakened_) {
        kill();
    }
    else {
        int dmg = std::max(1, max_hp_ / 3);
        takeDamage(dmg);
        weakened_ = true;
    }
}

void Enemy::applyAreaHit() {
    if (isDead()) {
        return;
    }
    int dmg = std::max(1, max_hp_ / 3);
    takeDamage(dmg);
}