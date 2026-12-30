#pragma once
#include"TargetingStrategy.h"
#include"Element.h"
#include"Enemy.h"
#include"Field.h"
#include"Settings.h"
#include<unordered_set>
#include<memory>
#include<algorithm>

struct InRadiusFun {
    double radius;
    double tower_pos;

    explicit InRadiusFun(double r = Settings::base_tower_area_rad, double t_pos = Settings::base_tower_pos) : radius(r), tower_pos(t_pos) {}

    bool operator()(const std::shared_ptr<Enemy>& enemy) const {
        return enemy && !enemy->isDead() && enemy->getDistanceToTower(tower_pos) <= radius;
    }
};

struct ElementFun {
    Element element;
    mutable std::unordered_set<std::shared_ptr<Enemy>> weakened_enemies;

    explicit ElementFun(Element elem) : element(elem) {}

    bool operator()(const std::shared_ptr<Enemy>& enemy) const {
        if (!enemy || enemy->isDead()) {
            return false;
        }
        if (enemy->isWeakened()) {
            weakened_enemies.insert(enemy);
        }
        return enemy->getWeakness() == element;
    }
};

struct CloserToTowerComparator {
    double tower_pos;

    explicit CloserToTowerComparator(double t_pos = Settings::base_tower_pos) : tower_pos(t_pos) {}

    bool operator()(const std::shared_ptr<Enemy>& a, const std::shared_ptr<Enemy>& b) const {
        return a->getDistanceToTower(tower_pos) < b->getDistanceToTower(tower_pos);
    }
};

struct ThickerComparator {
    bool operator()(const std::shared_ptr<Enemy>& a, const std::shared_ptr<Enemy>& b) const {
        if (a->getHp() != b->getHp()) {
            return a->getHp() > b->getHp();
        }
        return a->getMaxHp() > b->getMaxHp();
    }
};

class Tower {
private:
    int hp_;
    double area_radius_;
    TargetingStrategy strategy_ = TargetingStrategy::ClosestToTower;
    std::shared_ptr<Enemy> current_target_;

public:
    explicit Tower(int hp = Settings::base_tower_hp, double area_radius = Settings::base_tower_area_rad) : hp_(hp), area_radius_(area_radius) {}

    void takeDamage(int amount);

    bool isDestroyed() const { return hp_ <= 0; }
    int getHp() const { return hp_; }
    double getAreaRadius() const { return area_radius_; }

    void setStrategy(TargetingStrategy strategy) { strategy_ = strategy; }
    TargetingStrategy getStrategy() const { return strategy_; }

    std::shared_ptr<Enemy> getCurrentTarget() const { return current_target_; }
    void setCurrentTarget(std::shared_ptr<Enemy> target) { current_target_ = std::move(target); }

    std::vector<std::shared_ptr<Enemy>> getSortedCandidates(const Field& field) const;

    std::shared_ptr<Enemy> suggestTarget(const Field& field);

    bool performSingleAttack();

    int performElementalAttack(Field& field, Element element);

    int performAreaAttack(Field& field);
};

