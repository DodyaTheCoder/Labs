#pragma once
#include"Enemy.h"

class Goblin : public Enemy {
public:
    Goblin(double speed, int damage, int hp = 3, double start_pos = 0.0) : Enemy("goblin", speed, damage, hp, start_pos) {}

    Element getWeakness() const override;

    double getEffectiveSpeed() const override;
};
