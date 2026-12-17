#include "Egg.h"
#include"Settings.h"


int Egg::GetValue() {
	return amount;
}

Egg::Egg() {
	cost = Settings::eggcost;
	name = "яйцо";
}