#pragma once
#include"Element.h"
#include"Settings.h"
#include<string>

class Enemy {
protected:
    std::string name_;
    int max_hp_ = Settings::enemy_max_hp;
    int hp_;
    double base_speed_;
    double posiiton_;
    int damage_;
    bool weakened_ = false;

public:

    Enemy(std::string name, double speed, int damage, int hp = Settings::base_tower_hp, double start_pos = 0.0) : name_(std::move(name)), hp_(hp), base_speed_(speed), posiiton_(start_pos), damage_(damage) {};

    virtual ~Enemy() = default;

    virtual Element getWeakness() const = 0;

    virtual double getEffectiveSpeed() const = 0;

    void move();

    bool hasReachedTower(double tower_pos = Settings::base_tower_pos) const;

    void takeDamage(int amount);

    void kill();

    void applyElementalHit(Element attack_element);

    void applyAreaHit();

    const std::string& getName() const { return name_; }
    int getHp() const { return hp_; }
    int getMaxHp() const { return max_hp_; }
    int getDamage() const { return damage_; }
    double getPosition() const { return posiiton_; }
    bool isWeakened() const { return weakened_; }
    bool isWounded() const { return hp_ < max_hp_; }
    bool isDead() const { return hp_ <= 0; }
    double getDistanceToTower(double tower_pos = Settings::base_tower_pos) const { return std::max(0.0, tower_pos - posiiton_); }
};

