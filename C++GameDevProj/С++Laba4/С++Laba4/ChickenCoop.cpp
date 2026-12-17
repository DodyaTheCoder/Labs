#include "ChickenCoop.h"
#include"Settings.h"

std::unique_ptr<Productor> ChickenCoop::clone() const {
	return std::make_unique<ChickenCoop>(*this);
};

void ChickenCoop::eat(std::span<std::unique_ptr<Resource>> res) {
	starving = res[0]->GetValue() < Settings::grainperchick * amount;
	if (!starving) res[0]->Change(-Settings::grainperchick * amount);
};

void ChickenCoop::Create(std::span<std::unique_ptr<Resource>> res) {
	if (!starving) {
		res[2]->Change(Settings::eggperchick * amount);
	}
};

ChickenCoop::ChickenCoop() {
	entitycost = Settings::chickencost;
	name = "Курятник";
}