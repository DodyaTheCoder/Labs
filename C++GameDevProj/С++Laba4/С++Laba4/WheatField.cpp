#include "WheatField.h"
#include"Settings.h"
#include<conio.h>

std::unique_ptr<Productor> WheatField::clone() const {
	return std::make_unique<WheatField>(*this);
};

void WheatField::eat(std::span<std::unique_ptr<Resource>> res) {};

void WheatField::Create(std::span<std::unique_ptr<Resource>> res) {
	res[0]->Change(amount*Settings::wheatperwheatfield);
};

WheatField::WheatField() {
	entitycost = Settings::wheatfieldcost;
	name = "Пшеничное поле";
}