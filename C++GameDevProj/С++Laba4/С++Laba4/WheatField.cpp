#include "WheatField.h"
#include"Settings.h"

std::unique_ptr<Productor> WheatField::clone() const {
	return std::make_unique<WheatField>(*this);
};

void WheatField::eat(std::span<std::unique_ptr<Resource>> res) {};

void WheatField::Create(std::span<std::unique_ptr<Resource>> res) {
	res[0]->Change(Settings::wheatperwheatfield);
};

WheatField::WheatField() {
	entitycost = -1;
}