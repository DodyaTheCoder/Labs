#pragma once
#include"Enemy.h"

class Ent : public Enemy {
public:
    Ent(double speed, int damage, int hp = 3, double start_pos = 0.0) : Enemy("ent", speed, damage, hp, start_pos) {}

    Element getWeakness() const override;

    double getEffectiveSpeed() const override;
};

