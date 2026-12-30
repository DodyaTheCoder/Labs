#pragma once
#include"Tower.h"
#include"Enemy.h"
#include"Settings.h"
#include<algorithm>
#include<iostream>
#include<memory>
#include<vector>

class Radar {
private:
    std::vector<std::weak_ptr<Enemy>> tracked_enemies_;

public:
    Radar() = default;

    void TrackField(const Field& field);

    void PrintApproachReport(double tower_pos = Settings::base_tower_pos) const;

    void UpdateAfterAttack(double tower_pos = Settings::base_tower_pos);

    void PrintEnemiesInRadius(double radius = Settings::base_tower_area_rad) const;
};