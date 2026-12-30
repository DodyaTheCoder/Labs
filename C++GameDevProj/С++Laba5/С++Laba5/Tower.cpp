#include "Tower.h"

void Tower::takeDamage(int amount) {
    hp_ = std::max(0, hp_ - amount);
}

std::vector<std::shared_ptr<Enemy>> Tower::getSortedCandidates(const Field& field) const {
    std::vector<std::shared_ptr<Enemy>> candidates;
    for (const auto& enemy : field.getEnemies()) {
        if (enemy && !enemy->isDead()) {
            candidates.push_back(enemy);
        }
    }

    const double tower_pos = field.getTowerPosition();

    switch (strategy_) {
    case TargetingStrategy::ClosestToTower:
        std::sort(candidates.begin(), candidates.end(), CloserToTowerComparator{ tower_pos });
        break;
    case TargetingStrategy::Thickest:
        std::sort(candidates.begin(), candidates.end(), ThickerComparator{});
        break;
    case TargetingStrategy::Fastest:
        std::sort(candidates.begin(), candidates.end(),
            [](const std::shared_ptr<Enemy>& a, const std::shared_ptr<Enemy>& b) {
                return a->getEffectiveSpeed() > b->getEffectiveSpeed();
            });
        break;
    }
    return candidates;
}

std::shared_ptr<Enemy> Tower::suggestTarget(const Field& field) {
    auto candidates = getSortedCandidates(field);
    current_target_ = candidates.empty() ? nullptr : candidates.front();
    return current_target_;
}

bool Tower::performSingleAttack() {
    if (!current_target_ || current_target_->isDead()) {
        current_target_.reset();
        return false;
    }
    current_target_->kill();
    current_target_.reset();
    return true;
}

int Tower::performElementalAttack(Field& field, Element element) {
    ElementFun elem_functor{ element };
    const auto& enemies = field.getEnemies();

    size_t affected_count = static_cast<size_t>(std::count_if(enemies.begin(), enemies.end(), elem_functor));

    std::for_each(enemies.begin(), enemies.end(), [&](const std::shared_ptr<Enemy>& enemy) {
        if (elem_functor(enemy)) {
            enemy->applyElementalHit(element);
            if (enemy->isWeakened() && !enemy->isDead()) {
                elem_functor.weakened_enemies.insert(enemy);
            }
        }
        });

    if (current_target_ && current_target_->isDead()) {
        current_target_.reset();
    }

    return affected_count;
}

int Tower::performAreaAttack(Field& field) {
    InRadiusFun in_radius{ area_radius_, field.getTowerPosition() };
    const auto& enemies = field.getEnemies();
    size_t hit_count = 0;

    std::for_each(enemies.begin(), enemies.end(), [&](const std::shared_ptr<Enemy>& enemy) {
        if (in_radius(enemy)) {
            enemy->applyAreaHit();
            ++hit_count;
        }
        });

    if (current_target_ && current_target_->isDead()) {
        current_target_.reset();
    }

    return hit_count;
}