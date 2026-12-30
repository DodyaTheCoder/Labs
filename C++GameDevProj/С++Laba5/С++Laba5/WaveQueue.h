#pragma once
#include"WaveGenerator.h"
#include<list>
#include<string>
#include<stdexcept>

class WaveQueue {
private:
    std::list<std::vector<std::unique_ptr<Enemy>>> waves_;

public:
    WaveQueue() = default;

    explicit WaveQueue(std::list<std::vector<std::unique_ptr<Enemy>>>&& waves) : waves_(std::move(waves)) {}

    WaveQueue(std::initializer_list<std::string> wave_t);

    void pushBack(std::vector<std::unique_ptr<Enemy>>&& wave);

    void pushFront(std::vector<std::unique_ptr<Enemy>>&& wave);

    std::vector<std::unique_ptr<Enemy>> popFront();

    const std::vector<std::unique_ptr<Enemy>>& peekFront() const;

    bool isempty() const { return waves_.empty(); }
    size_t size() const { return waves_.size(); }
};

