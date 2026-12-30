#pragma once
#include"Field.h"
#include"WaveGenerator.h"
#include"WaveQueue.h"
#include"Tower.h"
#include"Radar.h"
#include"Settings.h"
#include<iostream>

class Game {
private:
    WaveQueue wave_queue_;
    Field field_;
    Tower tower_;
    Radar radar_;
    int turn_ = 0;

    static int readInt(const std::string& prompt);

    void spawnNextWaveIfNeeded();

    void enemyPhase();

    void handleSingleAttack();

    void handleMassAttack();

    void towerPhase();

    void summaryPhase() const;

public: 
    Game() : wave_queue_(WaveGenerator{}.generateDefaultWaves()), field_(), tower_() {}

    Game(std::initializer_list<std::string> level_waves, int tower_hp = Settings::base_tower_hp, double field_length = Settings::base_tower_pos) : wave_queue_(level_waves), field_(field_length), tower_(tower_hp, Settings::base_tower_area_rad) {}
    
    void run();
};

