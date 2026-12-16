#include "Grain.h"
#include"Settings.h"

int Grain::GetCount() {
	return count;
}

int Grain::GetValue() {
	return amount;
}

Grain::Grain() {
	cost = Settings::graincost;
	name = "пшеница";
}
