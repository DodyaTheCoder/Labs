#include "WaveGenerator.h"

std::unique_ptr<Enemy> WaveGenerator::createEnemy(const std::string& type, double speed, int damage) {
    if (type == "goblin") {
        return std::make_unique<Goblin>(speed, damage);
    }
    if (type == "slime") {
        return std::make_unique<Slime>(speed, damage);
    }
    if (type == "ent") {
        return std::make_unique<Ent>(speed, damage);
    }
    throw std::invalid_argument("Неизвестный тип врага: " + type);
}

std::unique_ptr<Enemy> WaveGenerator::CreateByTaken(const std::string& t) {

    const size_t first_colon = t.find(':');
    if (first_colon == std::string::npos) {
        throw std::invalid_argument("Некорректный формат врага: " + t);
    }

    const size_t second_colon = t.find(':', first_colon + 1);
    if (second_colon == std::string::npos) {
        throw std::invalid_argument("Отсутствует параметр урона: " + t);
    }

    std::string type = t.substr(0, first_colon);

    std::string speed_part = t.substr(first_colon + 1, second_colon - first_colon - 1);
    const size_t spd_pos = speed_part.find("spd");
    if (spd_pos != std::string::npos) {
        speed_part = speed_part.substr(0, spd_pos);
    }
    double speed = std::stod(speed_part);

    std::string dmg_part = t.substr(second_colon + 1);
    const size_t dmg_pos = dmg_part.find("dmg");
    if (dmg_pos != std::string::npos) {
        dmg_part = dmg_part.substr(0, dmg_pos);
    }
    int damage = std::stoi(dmg_part);

    return createEnemy(type, speed, damage);
}


std::vector<std::unique_ptr<Enemy>> WaveGenerator::generateWave(const std::string& wave_description) const {
    std::vector<std::unique_ptr<Enemy>> wave;
    size_t start = 0;

    while (start < wave_description.size()) {
        size_t sem = wave_description.find(';', start);
        std::string enemy_t = sem == std::string::npos ? wave_description.substr(start) : wave_description.substr(start, sem - start);

        if (!enemy_t.empty()) {
            wave.push_back(CreateByTaken(enemy_t));
        }

        if (sem == std::string::npos) {
            break;
        }
        start = sem + 1;
    }

    return wave;
}

std::list<std::vector<std::unique_ptr<Enemy>>> WaveGenerator::generateWaves(std::initializer_list<std::string> wave_t) const {
    std::list<std::vector<std::unique_ptr<Enemy>>> wave_queue;
    for (auto& desc : wave_t) {
        wave_queue.push_back(generateWave(desc));
    }
    return wave_queue;
}

std::list<std::vector<std::unique_ptr<Enemy>>> WaveGenerator::generateDefaultWaves() const {
    return generateWaves(Settings::base_waves);
}