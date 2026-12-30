#include "Radar.h"

void Radar::TrackField(const Field& field) {
    for (const auto& enemy : field.getEnemies()) {
        if (enemy) {
            tracked_enemies_.emplace_back(enemy);
        }
    }
}

void Radar::PrintApproachReport(double tower_pos) const {
    std::cout << "\n[РАДАР СЧИТЫВАЕТ ПРИБЛИЖЕНИЕ]\n";
    if (tracked_enemies_.empty()) {
        std::cout << "Целей на радаре нет.\n";
        return;
    }

    for (size_t i = 0; i < tracked_enemies_.size(); ++i) {
        if (auto enemy = tracked_enemies_[i].lock()) {
            std::cout << "Цель номер" << i << ": " << enemy->getName() << " | HP: " << enemy->getHp() << "/" << enemy->getMaxHp() << " | Дистанция до башни: " << enemy->getDistanceToTower(tower_pos) << " кл." << (enemy->isWeakened() ? " [ОСЛАБЛЕН]" : "") << "\n";
        }
        else {
            std::cout << "Цель номер" << i << ": цель потеряна\n";
        }
    }
}

void Radar::UpdateAfterAttack(double tower_pos) {
    std::cout << "\n[РАДАР ПЕРЕЗАПУСК ПОСЛЕ АТАКИ]\n";
    bool any_lost = false;

    for (size_t i = 0; i < tracked_enemies_.size(); ++i) {
        if (auto enemy = tracked_enemies_[i].lock()) {
            std::cout << "Цель номер" << i << " (" << enemy->getName()
                << ") в строю, дистанция: "
                << enemy->getDistanceToTower(tower_pos) << " кл.\n";
        }
        else {
            std::cout << "Цель номер" << i << ": цель потеряна\n";
            any_lost = true;
        }
    }

    if (!any_lost && !tracked_enemies_.empty()) {
        std::cout << "Потерь среди отслеживаемых целей нет.\n";
    }

    tracked_enemies_.erase(
        std::remove_if(tracked_enemies_.begin(), tracked_enemies_.end(),
            [](const std::weak_ptr<Enemy>& wp) { return wp.expired(); }),
        tracked_enemies_.end()
    );
}

void Radar::PrintEnemiesInRadius(double radius) const {
    InRadiusFun in_radius{ radius, Settings::base_tower_pos };
    std::cout << "\n[РАДАР ОТСЛЕЖИВАНИЕ ВРАГОВ В РАДИУСЕ " << radius << "]\n";

    size_t count = 0;

    for (int i = 0; i < tracked_enemies_.size(); i++) {
        if (auto enemy = tracked_enemies_[i].lock()) {
            if (in_radius(enemy)) {
                std::cout << "! " << enemy->getName()
                    << " (дистанция: " << enemy->getDistanceToTower(Settings::base_tower_pos)
                    << " кл., HP: " << enemy->getHp() << ")\n";
                ++count;
            }
        }
    }

    if (count == 0) {
        std::cout << "В опасной зоне врагов нет.\n";
    }
}