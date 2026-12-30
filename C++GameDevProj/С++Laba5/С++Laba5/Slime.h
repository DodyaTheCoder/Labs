#pragma once
#include"Enemy.h"

class Slime : public Enemy {
public:
    Slime(double speed, int damage, int hp = 3, double start_pos = 0.0) : Enemy("slime", speed, damage, hp, start_pos) {}

    Element getWeakness() const override;

    double getEffectiveSpeed() const override;
};

