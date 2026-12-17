#include "Productor.h"

Productor::~Productor() = default;

void Productor::IncreaseAmount(int num) {
	amount += num;
}

std::string Productor::GetName() {
	return name;
}

int Productor::GetAmount() {
	return amount;
}