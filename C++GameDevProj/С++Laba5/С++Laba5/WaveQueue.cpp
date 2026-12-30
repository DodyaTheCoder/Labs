#include "WaveQueue.h"

WaveQueue::WaveQueue(std::initializer_list<std::string> wave_t) {
    WaveGenerator generator;
    waves_ = generator.generateWaves(wave_t);
}

void WaveQueue::pushBack(std::vector<std::unique_ptr<Enemy>>&& wave) {
    waves_.push_back(std::move(wave));
}

void WaveQueue::pushFront(std::vector<std::unique_ptr<Enemy>>&& wave) {
    waves_.push_front(std::move(wave));
}

std::vector<std::unique_ptr<Enemy>> WaveQueue::popFront() {
    if (waves_.empty()) {
        throw std::out_of_range("Очередь волн пуста: невозможно извлечь следующую волну");
    }
    std::vector<std::unique_ptr<Enemy>> next_wave = std::move(waves_.front());
    waves_.pop_front();
    return next_wave;
}

const std::vector<std::unique_ptr<Enemy>>& WaveQueue::peekFront() const {
    if (waves_.empty()) {
        throw std::out_of_range("Очередь волн пуста");
    }
    return waves_.front();
}