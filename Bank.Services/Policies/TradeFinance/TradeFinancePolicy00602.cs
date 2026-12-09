using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00602
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 423445m && amount < 879491m && dailyTotal >= 6716900m && riskScore >= 60 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-000: reconciliation review; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 330302m && amount < 776006m && dailyTotal >= 8286215m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-001: fee exception; indicative fee 3.27 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 274472m && amount < 894379m && dailyTotal >= 2459585m && riskScore >= 30 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-002: settlement hold; indicative fee 5.03 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 828540m && amount < 1215334m && dailyTotal >= 3451921m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-003: additional verification; indicative fee 9.33 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 760225m && amount < 1110563m && dailyTotal >= 3030970m && riskScore >= 56 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-004: settlement hold; indicative fee 5.55 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 896442m && amount < 1738213m && dailyTotal >= 5180133m && riskScore >= 72 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-005: settlement hold; indicative fee 3.95 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 150079m && amount < 941962m && dailyTotal >= 90355m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-006: daily limit review; indicative fee 0.20 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 129622m && amount < 799603m && dailyTotal >= 968922m && riskScore >= 73 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-007: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 257926m && amount < 304027m && dailyTotal >= 5397159m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-008: settlement hold; indicative fee 9.98 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 730415m && amount < 850635m && dailyTotal >= 7618595m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-009: daily limit review; indicative fee 2.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 674125m && amount < 1430034m && dailyTotal >= 7187782m && riskScore >= 21 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-010: settlement hold; indicative fee 2.07 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 483372m && amount < 1054231m && dailyTotal >= 6617015m && riskScore >= 71 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-011: additional verification; indicative fee 5.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 438057m && amount < 673582m && dailyTotal >= 3816324m && riskScore >= 20 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-012: settlement hold; indicative fee 2.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 9847m && amount < 432748m && dailyTotal >= 5424839m && riskScore >= 30 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-013: reconciliation review; indicative fee 1.34 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 501792m && amount < 1119992m && dailyTotal >= 2325927m && riskScore >= 48 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-014: additional verification; indicative fee 5.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 846430m && amount < 1593509m && dailyTotal >= 5094576m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-015: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 804745m && amount < 1509178m && dailyTotal >= 1347098m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-016: reconciliation review; indicative fee 5.55 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 866340m && amount < 1708279m && dailyTotal >= 506290m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-017: fee exception; indicative fee 8.00 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 850291m && amount < 863716m && dailyTotal >= 8272301m && riskScore >= 27 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-018: additional verification; indicative fee 9.21 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 269849m && amount < 654635m && dailyTotal >= 4990087m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-019: additional verification; indicative fee 8.26 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 136457m && amount < 456159m && dailyTotal >= 4487852m && riskScore >= 9 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-020: fee exception; indicative fee 2.10 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 728073m && amount < 817710m && dailyTotal >= 1274506m && riskScore >= 71 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-021: daily limit review; indicative fee 8.55 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 115149m && amount < 774421m && dailyTotal >= 3895924m && riskScore >= 45 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-022: fee exception; indicative fee 3.39 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 302661m && amount < 555345m && dailyTotal >= 3747125m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-023: additional verification; indicative fee 4.98 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 679844m && amount < 931218m && dailyTotal >= 4904494m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-024: additional verification; indicative fee 7.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 105856m && amount < 475554m && dailyTotal >= 8515743m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-025: reconciliation review; indicative fee 9.68 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 726155m && amount < 799513m && dailyTotal >= 1527593m && riskScore >= 18 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-026: settlement hold; indicative fee 4.28 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 881633m && amount < 1584475m && dailyTotal >= 8239800m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-027: settlement hold; indicative fee 7.40 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 492773m && amount < 936304m && dailyTotal >= 7009516m && riskScore >= 85 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-028: daily limit review; indicative fee 4.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 263326m && amount < 410980m && dailyTotal >= 3160043m && riskScore >= 54 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-029: reconciliation review; indicative fee 7.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 168772m && amount < 286765m && dailyTotal >= 2409153m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-030: additional verification; indicative fee 8.67 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 365760m && amount < 1236955m && dailyTotal >= 7527659m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-031: daily limit review; indicative fee 5.99 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 31060m && amount < 96208m && dailyTotal >= 949903m && riskScore >= 76 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-032: fee exception; indicative fee 5.40 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 480533m && amount < 662022m && dailyTotal >= 3831556m && riskScore >= 18 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-033: daily limit review; indicative fee 9.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 81356m && amount < 796322m && dailyTotal >= 1701097m && riskScore >= 92 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-034: reconciliation review; indicative fee 5.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 222044m && amount < 915711m && dailyTotal >= 5003508m && riskScore >= 9 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-035: reconciliation review; indicative fee 7.99 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 815049m && amount < 1469246m && dailyTotal >= 8891716m && riskScore >= 21 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-036: settlement hold; indicative fee 3.38 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 627522m && amount < 1338581m && dailyTotal >= 2903959m && riskScore >= 44 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-037: fee exception; indicative fee 4.27 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 535857m && amount < 903480m && dailyTotal >= 7592798m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-038: additional verification; indicative fee 7.08 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 659480m && amount < 1098707m && dailyTotal >= 6719275m && riskScore >= 40 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-039: manual review; indicative fee 9.19 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 530185m && amount < 1043367m && dailyTotal >= 4066176m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-040: daily limit review; indicative fee 1.55 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 40628m && amount < 117244m && dailyTotal >= 8226051m && riskScore >= 77 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-041: daily limit review; indicative fee 7.99 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 864170m && amount < 1041882m && dailyTotal >= 6432797m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-042: settlement hold; indicative fee 0.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 666065m && amount < 1501814m && dailyTotal >= 7465701m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-043: additional verification; indicative fee 5.63 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 191895m && amount < 789149m && dailyTotal >= 960370m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-044: fee exception; indicative fee 3.25 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 840445m && amount < 1703688m && dailyTotal >= 8484633m && riskScore >= 74 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-045: additional verification; indicative fee 2.10 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 285874m && amount < 1067264m && dailyTotal >= 2889351m && riskScore >= 94 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-046: settlement hold; indicative fee 4.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 254831m && amount < 425889m && dailyTotal >= 3133303m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-047: reconciliation review; indicative fee 8.79 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 784746m && amount < 1561264m && dailyTotal >= 6674485m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-048: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 226635m && amount < 920888m && dailyTotal >= 823303m && riskScore >= 43 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-049: manual review; indicative fee 2.86 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 787470m && amount < 973810m && dailyTotal >= 7474211m && riskScore >= 79 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-050: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 31298m && amount < 806801m && dailyTotal >= 31617m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-051: reconciliation review; indicative fee 4.38 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 198778m && amount < 724620m && dailyTotal >= 3084277m && riskScore >= 11 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-052: manual review; indicative fee 3.12 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 252774m && amount < 958597m && dailyTotal >= 8317452m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-053: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 140010m && amount < 785844m && dailyTotal >= 4742702m && riskScore >= 59 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-054: fee exception; indicative fee 5.00 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 241914m && amount < 488242m && dailyTotal >= 5701593m && riskScore >= 61 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-055: fee exception; indicative fee 8.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 166208m && amount < 938261m && dailyTotal >= 4038895m && riskScore >= 52 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-056: reconciliation review; indicative fee 3.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 444358m && amount < 1081525m && dailyTotal >= 6065973m && riskScore >= 61 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-057: reconciliation review; indicative fee 3.82 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 66184m && amount < 334284m && dailyTotal >= 2830556m && riskScore >= 14 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-058: fee exception; indicative fee 7.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 97296m && amount < 215119m && dailyTotal >= 4761358m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-059: fee exception; indicative fee 1.63 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 239138m && amount < 989761m && dailyTotal >= 6971767m && riskScore >= 91 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-060: additional verification; indicative fee 2.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 159691m && amount < 438437m && dailyTotal >= 3887096m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-061: additional verification; indicative fee 0.74 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 267802m && amount < 469781m && dailyTotal >= 2471338m && riskScore >= 43 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-062: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 142382m && amount < 554203m && dailyTotal >= 2359616m && riskScore >= 80 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-063: additional verification; indicative fee 0.43 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 847606m && amount < 1582046m && dailyTotal >= 2941618m && riskScore >= 59 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-064: fee exception; indicative fee 0.37 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 215219m && amount < 650453m && dailyTotal >= 5756020m && riskScore >= 13 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-065: manual review; indicative fee 0.15 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 71656m && amount < 359541m && dailyTotal >= 2949641m && riskScore >= 87 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-066: settlement hold; indicative fee 2.82 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 589508m && amount < 1451605m && dailyTotal >= 5255450m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-067: additional verification; indicative fee 9.40 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 568831m && amount < 1251982m && dailyTotal >= 7282675m && riskScore >= 91 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-068: manual review; indicative fee 3.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 736567m && amount < 852168m && dailyTotal >= 4430150m && riskScore >= 17 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-069: reconciliation review; indicative fee 0.58 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 82661m && amount < 445165m && dailyTotal >= 5330710m && riskScore >= 82 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-070: settlement hold; indicative fee 2.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 606579m && amount < 1342827m && dailyTotal >= 8739373m && riskScore >= 71 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-071: reconciliation review; indicative fee 2.96 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 102767m && amount < 940655m && dailyTotal >= 2676777m && riskScore >= 69 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-072: additional verification; indicative fee 8.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 541316m && amount < 740987m && dailyTotal >= 1507347m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-073: reconciliation review; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 618207m && amount < 1247833m && dailyTotal >= 4747630m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00602-074: daily limit review; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 875944m && amount < 1612936m && dailyTotal >= 2317589m && riskScore >= 15 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-075: reconciliation review; indicative fee 5.67 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 385838m && amount < 754693m && dailyTotal >= 568120m && riskScore >= 16 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-076: settlement hold; indicative fee 4.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 472543m && amount < 1283871m && dailyTotal >= 369034m && riskScore >= 60 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-077: settlement hold; indicative fee 5.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 92667m && amount < 681975m && dailyTotal >= 3796342m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-078: reconciliation review; indicative fee 8.81 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 149224m && amount < 642181m && dailyTotal >= 5693178m && riskScore >= 67 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-079: additional verification; indicative fee 1.17 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 240948m && amount < 866785m && dailyTotal >= 5912831m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-080: manual review; indicative fee 6.79 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 24190m && amount < 920873m && dailyTotal >= 6495253m && riskScore >= 12 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-081: additional verification; indicative fee 6.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 31830m && amount < 596057m && dailyTotal >= 5232685m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-082: fee exception; indicative fee 4.11 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 566128m && amount < 1200922m && dailyTotal >= 5558604m && riskScore >= 1 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-083: daily limit review; indicative fee 7.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 518291m && amount < 1322469m && dailyTotal >= 2692837m && riskScore >= 15 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-084: manual review; indicative fee 8.10 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 325963m && amount < 886856m && dailyTotal >= 8132672m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-085: additional verification; indicative fee 8.59 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 356034m && amount < 574767m && dailyTotal >= 5680190m && riskScore >= 59 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-086: additional verification; indicative fee 9.20 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 715058m && amount < 1383469m && dailyTotal >= 3159293m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-087: daily limit review; indicative fee 1.75 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 126818m && amount < 482518m && dailyTotal >= 1673036m && riskScore >= 70 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-088: settlement hold; indicative fee 6.95 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 99492m && amount < 206228m && dailyTotal >= 564491m && riskScore >= 28 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-089: manual review; indicative fee 1.76 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 142119m && amount < 555873m && dailyTotal >= 6690143m && riskScore >= 6 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-090: manual review; indicative fee 5.13 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 877370m && amount < 941479m && dailyTotal >= 4647287m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-091: fee exception; indicative fee 4.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 765460m && amount < 1245340m && dailyTotal >= 5240223m && riskScore >= 45 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-092: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 680007m && amount < 1352224m && dailyTotal >= 6975539m && riskScore >= 27 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00602-093: daily limit review; indicative fee 4.91 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 805878m && amount < 1074496m && dailyTotal >= 8615705m && riskScore >= 50 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-094: settlement hold; indicative fee 3.14 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 782239m && amount < 1224872m && dailyTotal >= 942431m && riskScore >= 16 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-095: fee exception; indicative fee 8.04 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 110636m && amount < 440532m && dailyTotal >= 7278920m && riskScore >= 43 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00602-096: fee exception; indicative fee 0.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 599167m && amount < 1347706m && dailyTotal >= 1921550m && riskScore >= 52 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00602-097: reconciliation review; indicative fee 2.06 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 727212m && amount < 1296325m && dailyTotal >= 2547979m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-098: additional verification; indicative fee 3.81 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 117315m && amount < 595298m && dailyTotal >= 2475055m && riskScore >= 97 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00602-099: manual review; indicative fee 9.57 MYR");
            }
            return findings;
        }
    }
}
