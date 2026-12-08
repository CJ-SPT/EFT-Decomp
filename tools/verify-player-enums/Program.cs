using System;
using ClientReimplementation.Probe;

int cases = PlayerEnumsBehavioralProbe.Verify();
int contracts = PlayerEnumsContractProbe.Verify();
Console.WriteLine("PLAYER_ENUMS_MANAGED_OK cases=" + cases);
Console.WriteLine("PLAYER_ENUMS_CONTRACT_MANAGED_OK checks=" + contracts);
