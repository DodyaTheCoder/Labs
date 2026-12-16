#include "Egg.h"
#include"Settings.h"

int Egg::GetCount() {
	return count;
}

int Egg::GetValue() {
	return amount;
}

Egg::Egg() {
	cost = Settings::eggcost;
	name = "яйцо";
}