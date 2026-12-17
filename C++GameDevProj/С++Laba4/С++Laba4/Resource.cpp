#include "Resource.h"
#include<string>

Resource::~Resource() = default;

void Resource::Change(int amount) {
	this->amount += amount;
};

int Resource::GetCost() {
	return cost;
}

std::string Resource::GetName() {
	return name;
}

int Resource::GetCount() {
	return amount;
}