#include "CowShed.h"
#include"Settings.h"

std::unique_ptr<Productor> CowShed::clone() const {
	return std::make_unique<CowShed>(*this);
};

void CowShed::eat(std::span<std::unique_ptr<Resource>> res) {
	starving = res[0]->GetValue() < Settings::grainpercow * amount;
	if (!starving) res[0]->Change(-Settings::grainpercow * amount);
};

void CowShed::Create(std::span<std::unique_ptr<Resource>> res) {
	if (!starving) {
		res[1]->Change(Settings::milkpercow*amount);
	}
};

CowShed::CowShed() {
	entitycost = Settings::cowcost;
	name = "Загон коров";
}
