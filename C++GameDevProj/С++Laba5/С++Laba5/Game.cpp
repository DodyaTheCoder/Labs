#include "Game.h"


void Game::run() {
    while (!tower_.isDestroyed() && (!wave_queue_.isempty() || !field_.isempty())) {
        ++turn_;
        std::cout << "\nХОД " << turn_ << "\n";
        spawnNextWaveIfNeeded();
        enemyPhase();
        if (tower_.isDestroyed()) {
            break;
        }
        towerPhase();
        summaryPhase();
    }

    if (tower_.isDestroyed()) {
        std::cout << "ПОРАЖЕНИЕ! БАШНЯ УПАЛА\n";
    }
    else {
        std::cout << "ГОЙДА! Все волны успешно побиты, башня устояла!!!";
    }
}

int Game::readInt(const std::string& prompt) {
    int value = 0;
    while (true) {
        std::cout << prompt;
        if (std::cin >> value) {
            return value;
        }
        std::cin.clear();
        std::cout << "введите целое число.\n";
    }
}

void Game::spawnNextWaveIfNeeded() {
    if (field_.isempty() && !wave_queue_.isempty()) {
        std::cout << "\nНА ПОЛЕ ВЫХОДИТ НОВАЯ ВОЛНА ВРАГОВ!\n";
        field_.spawnWave(wave_queue_.popFront());
        radar_.TrackField(field_);
    }
}

void Game::enemyPhase() {
    std::cout << "\nВРАГИ НАСТУПАЮТ\n";
    int damage_taken = field_.moveEnemiesAndDealDamage();
    radar_.PrintApproachReport(field_.getTowerPosition());

    if (damage_taken > 0) {
        tower_.takeDamage(damage_taken);
        std::cout << "Внимание! Прорвавшиеся враги нанесли башне урон: " << damage_taken << " ед. (Здоровье башни: " << tower_.getHp() << ")\n";
    }
}

void Game::handleSingleAttack() {
    while (true) {
        std::cout << "\nТекущая стратегия наведения: ";
        switch (tower_.getStrategy()) {
        case TargetingStrategy::ClosestToTower:
            std::cout << "Ближайшая к башне\n";
            break;
        case TargetingStrategy::Thickest:
            std::cout << "Самая толстая по здоровью\n";
            break;
        case TargetingStrategy::Fastest:
            std::cout << "Самый быстрый\n";
            break;
        }

        auto suggested = tower_.suggestTarget(field_);
        if (!suggested) {
            std::cout << "На поле нет доступных целей.\n";
            return;
        }

        std::cout << "Предложенная цель: " << suggested->getName() << " | HP: " << suggested->getHp() << "/" << suggested->getMaxHp() << " | Дистанция: " << suggested->getDistanceToTower(field_.getTowerPosition()) << " кл. | Скорость: " << suggested->getEffectiveSpeed() << "\n";

        std::cout << "Действие с целью:\n" << "  1. Подтвердить и уничтожить цель\n" << "  2. Сменить стратегию наведения\n" << "  3. Выбрать цель вручную по индексу на поле\n";

        int choice = readInt("Ваш выбор: ");
        if (choice == 1) {
            if (tower_.performSingleAttack()) {
                std::cout << "Точечный выстрел! Цель гарантированно уничтожена.\n";
            }
            return;
        }
        else if (choice == 2) {
            std::cout << "Выберите стратегию:\n" << "  1. Ближайшая к башне\n" << "  2. Самая толстая по здоровью\n" << "  3. Самый быстрый\n";

            int strat = readInt("Номер стратегии: ");
            if (strat == 1) {
                tower_.setStrategy(TargetingStrategy::ClosestToTower);
            }
            else if (strat == 2) {
                tower_.setStrategy(TargetingStrategy::Thickest);
            }
            else if (strat == 3) {
                tower_.setStrategy(TargetingStrategy::Fastest);
            }
            else {
                std::cout << "Неизвестная стратегия.\n";
            }
        }
        else if (choice == 3) {
            const auto& enemies = field_.getEnemies();
            for (size_t i = 0; i < enemies.size(); ++i) {
                std::cout << "  [" << i << "] " << enemies[i]->getName() << " (HP: " << enemies[i]->getHp() << ", дистанция: " << enemies[i]->getDistanceToTower(field_.getTowerPosition()) << " кл.)\n";
            }
            int idx = readInt("Введите индекс врага: ");
            try {
                auto chosen = field_.getEnemyAt(static_cast<size_t>(idx));
                tower_.setCurrentTarget(chosen);
                if (tower_.performSingleAttack()) {
                    std::cout << "Точечный выстрел по врагу номер" << idx << "! Цель уничтожена.\n";
                }
                return;
            }
            catch (const std::out_of_range& e) {
                std::cout << "Ошибка: " << e.what() << "\n";
            }
        }
        else {
            std::cout << "Некорректный выбор, попробуйте снова.\n";
        }
    }
}

void Game::handleMassAttack() {
    while (true) {
        std::cout << "\nВыберите тип массовой атаки:\n"
            << "  1. Стихия: Молния\n"
            << "  2. Стихия: Огонь\n"
            << "  3. Удар по зоне (радиус " << tower_.getAreaRadius() << " кл. от башни)\n";

        int choice = readInt("Ваш выбор: ");
        if (choice == 1) {
            size_t hit = tower_.performElementalAttack(field_, Element::Lightning);
            std::cout << "Удар молнией! Задето врагов со слабостью: " << hit << "\n";
            return;
        }
        else if (choice == 2) {
            size_t hit = tower_.performElementalAttack(field_, Element::Fire);
            std::cout << "Огненный шквал! Задето врагов со слабостью: " << hit << "\n";
            return;
        }
        else if (choice == 3) {
            size_t hit = tower_.performAreaAttack(field_);
            std::cout << "Зонный удар вокруг башни! Задето врагов в радиусе: " << hit << "\n";
            return;
        }
        else {
            std::cout << "Некорректный выбор, попробуйте снова.\n";
        }
    }
}

void Game::towerPhase() {
    std::cout << "\nВРЕМЯ БАШНИ\n";
    if (field_.isempty()) {
        std::cout << "На поле нет врагов для атаки.\n";
        return;
    }

    radar_.PrintEnemiesInRadius(tower_.getAreaRadius());

    while (true) {
        std::cout << "\nВыберите тип атаки башни:\n"
            << "  1. Точечная атака\n"
            << "  2. Массовая атака (стихия или зона)\n";
        int action = readInt("Ваш выбор: ");

        if (action == 1) {
            handleSingleAttack();
            break;
        }
        else if (action == 2) {
            handleMassAttack();
            break;
        }
        else {
            std::cout << "Некорректная команда, введите 1 или 2.\n";
        }
    }

    field_.cleanupDead();
    radar_.UpdateAfterAttack(field_.getTowerPosition());
}

void Game::summaryPhase() const {
    std::cout << "\nИтог хода" << turn_ << " \n";
    std::cout << "Здоровье башни: " << tower_.getHp() << "\n";
    std::cout << "Волн осталось в очереди: " << wave_queue_.size() << "\n";

    int goblins = 0;
    int slimes = 0;
    int ents = 0;
    int total_hp = 0;
    std::string weakened_names;

    for (const auto& enemy : field_.getEnemies()) {
        if (!enemy || enemy->isDead()) {
            continue;
        }
        if (enemy->getName() == "goblin") {
            ++goblins;
        }
        else if (enemy->getName() == "slime") {
            ++slimes;
        }
        else if (enemy->getName() == "ent") {
            ++ents;
        }

        total_hp += enemy->getHp();

        if (enemy->isWeakened()) {
            if (!weakened_names.empty()) {
                weakened_names += ", ";
            }
            weakened_names += enemy->getName() + "(HP:" + std::to_string(enemy->getHp()) + ")";
        }
    }

    std::cout << "Врагов на поле: \n" << "Гоблины: " << goblins << ", Слаймы: " << slimes << ", Энты: " << ents << "\n";
    std::cout << "Ослабленные враги: " << (weakened_names.empty() ? "нет" : weakened_names) << "\n";
    std::cout << "Суммарное здоровье оставшихся врагов: " << total_hp << "\n";
}