using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00618
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 712295m && amount < 1486618m && dailyTotal >= 6875948m && riskScore >= 4 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-000: reconciliation review; indicative fee 8.13 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 784526m && amount < 870835m && dailyTotal >= 143142m && riskScore >= 8 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-001: fee exception; indicative fee 6.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 706576m && amount < 862283m && dailyTotal >= 6249712m && riskScore >= 73 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-002: reconciliation review; indicative fee 8.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 332129m && amount < 1189029m && dailyTotal >= 146112m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-003: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 812494m && amount < 1397559m && dailyTotal >= 7137348m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-004: additional verification; indicative fee 8.70 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 540265m && amount < 593547m && dailyTotal >= 8600451m && riskScore >= 83 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-005: fee exception; indicative fee 7.92 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 736605m && amount < 1544673m && dailyTotal >= 3991036m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-006: manual review; indicative fee 3.22 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 787852m && amount < 993281m && dailyTotal >= 469303m && riskScore >= 3 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-007: daily limit review; indicative fee 5.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 581889m && amount < 1288038m && dailyTotal >= 1847032m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-008: fee exception; indicative fee 4.83 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 413105m && amount < 634166m && dailyTotal >= 334994m && riskScore >= 97 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-009: additional verification; indicative fee 4.09 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 641570m && amount < 1072172m && dailyTotal >= 2582311m && riskScore >= 98 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-010: additional verification; indicative fee 1.45 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 721809m && amount < 751744m && dailyTotal >= 3229127m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-011: fee exception; indicative fee 8.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 107803m && amount < 789747m && dailyTotal >= 7076109m && riskScore >= 7 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-012: reconciliation review; indicative fee 5.05 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 74141m && amount < 634946m && dailyTotal >= 3994597m && riskScore >= 83 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-013: fee exception; indicative fee 3.91 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 656334m && amount < 892655m && dailyTotal >= 8515472m && riskScore >= 62 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-014: additional verification; indicative fee 7.65 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 139296m && amount < 989267m && dailyTotal >= 4675229m && riskScore >= 62 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-015: fee exception; indicative fee 5.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 601901m && amount < 693321m && dailyTotal >= 307808m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-016: reconciliation review; indicative fee 9.04 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 797420m && amount < 1342813m && dailyTotal >= 2839235m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-017: additional verification; indicative fee 0.90 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 456661m && amount < 538461m && dailyTotal >= 6355257m && riskScore >= 24 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-018: fee exception; indicative fee 0.50 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 90222m && amount < 376740m && dailyTotal >= 2832839m && riskScore >= 18 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-019: settlement hold; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 114255m && amount < 342950m && dailyTotal >= 5059601m && riskScore >= 14 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-020: manual review; indicative fee 0.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 399575m && amount < 668134m && dailyTotal >= 924182m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-021: reconciliation review; indicative fee 4.26 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 118802m && amount < 809018m && dailyTotal >= 265138m && riskScore >= 17 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-022: settlement hold; indicative fee 8.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 214326m && amount < 716586m && dailyTotal >= 3788322m && riskScore >= 88 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-023: reconciliation review; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 377561m && amount < 646650m && dailyTotal >= 6626483m && riskScore >= 97 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-024: manual review; indicative fee 5.74 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 558411m && amount < 1442160m && dailyTotal >= 8727226m && riskScore >= 92 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-025: additional verification; indicative fee 9.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 15740m && amount < 792190m && dailyTotal >= 6868277m && riskScore >= 87 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-026: manual review; indicative fee 8.20 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 245057m && amount < 666100m && dailyTotal >= 4544712m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-027: additional verification; indicative fee 8.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 529091m && amount < 751929m && dailyTotal >= 287091m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-028: additional verification; indicative fee 2.03 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 367632m && amount < 882758m && dailyTotal >= 2275193m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-029: manual review; indicative fee 7.06 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 291774m && amount < 831071m && dailyTotal >= 3553419m && riskScore >= 83 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-030: settlement hold; indicative fee 6.30 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 48491m && amount < 324498m && dailyTotal >= 3662308m && riskScore >= 27 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-031: settlement hold; indicative fee 1.32 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 196674m && amount < 1018723m && dailyTotal >= 3921928m && riskScore >= 9 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-032: daily limit review; indicative fee 4.44 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 260079m && amount < 798688m && dailyTotal >= 8188806m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-033: additional verification; indicative fee 7.63 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 566706m && amount < 1265913m && dailyTotal >= 5142578m && riskScore >= 70 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-034: settlement hold; indicative fee 3.32 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 133972m && amount < 577198m && dailyTotal >= 7881537m && riskScore >= 50 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-035: fee exception; indicative fee 4.27 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 606980m && amount < 630126m && dailyTotal >= 6865856m && riskScore >= 84 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-036: additional verification; indicative fee 2.55 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 55627m && amount < 343522m && dailyTotal >= 2785748m && riskScore >= 38 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-037: fee exception; indicative fee 3.76 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 436766m && amount < 932239m && dailyTotal >= 7599104m && riskScore >= 13 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-038: additional verification; indicative fee 9.37 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 649912m && amount < 694725m && dailyTotal >= 3238865m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-039: settlement hold; indicative fee 5.12 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 366269m && amount < 742910m && dailyTotal >= 766066m && riskScore >= 54 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-040: settlement hold; indicative fee 3.04 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 189636m && amount < 324245m && dailyTotal >= 5641853m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-041: manual review; indicative fee 1.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 364981m && amount < 661501m && dailyTotal >= 701640m && riskScore >= 38 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-042: reconciliation review; indicative fee 6.89 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 685498m && amount < 1302166m && dailyTotal >= 2634907m && riskScore >= 26 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-043: fee exception; indicative fee 5.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 769608m && amount < 1454550m && dailyTotal >= 4530714m && riskScore >= 17 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-044: additional verification; indicative fee 7.32 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 95268m && amount < 502768m && dailyTotal >= 1013301m && riskScore >= 75 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-045: daily limit review; indicative fee 7.53 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 150150m && amount < 827092m && dailyTotal >= 5390644m && riskScore >= 24 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-046: daily limit review; indicative fee 0.11 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 67163m && amount < 294588m && dailyTotal >= 6503002m && riskScore >= 68 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-047: daily limit review; indicative fee 0.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 334236m && amount < 925590m && dailyTotal >= 7553602m && riskScore >= 20 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-048: reconciliation review; indicative fee 9.02 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 401043m && amount < 702781m && dailyTotal >= 6577437m && riskScore >= 89 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-049: manual review; indicative fee 8.51 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 251478m && amount < 816291m && dailyTotal >= 119605m && riskScore >= 74 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-050: additional verification; indicative fee 1.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 815381m && amount < 1617607m && dailyTotal >= 8427378m && riskScore >= 94 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-051: reconciliation review; indicative fee 8.87 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 803338m && amount < 1124558m && dailyTotal >= 6872469m && riskScore >= 9 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-052: fee exception; indicative fee 4.45 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 817938m && amount < 1370473m && dailyTotal >= 553212m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-053: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 830099m && amount < 1415407m && dailyTotal >= 2827958m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-054: settlement hold; indicative fee 1.33 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 708396m && amount < 1067065m && dailyTotal >= 8354957m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-055: additional verification; indicative fee 8.25 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 824731m && amount < 933495m && dailyTotal >= 5179693m && riskScore >= 64 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-056: settlement hold; indicative fee 1.03 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 545275m && amount < 1307258m && dailyTotal >= 5771495m && riskScore >= 94 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-057: fee exception; indicative fee 4.00 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 757031m && amount < 909405m && dailyTotal >= 460199m && riskScore >= 33 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-058: settlement hold; indicative fee 0.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 454692m && amount < 476395m && dailyTotal >= 598416m && riskScore >= 91 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-059: reconciliation review; indicative fee 0.51 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 229796m && amount < 273527m && dailyTotal >= 3008448m && riskScore >= 2 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-060: fee exception; indicative fee 5.29 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 328838m && amount < 1150474m && dailyTotal >= 5411077m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-061: daily limit review; indicative fee 6.47 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 143268m && amount < 688898m && dailyTotal >= 8136181m && riskScore >= 43 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-062: settlement hold; indicative fee 4.40 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 592645m && amount < 1182991m && dailyTotal >= 4038387m && riskScore >= 43 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-063: fee exception; indicative fee 8.72 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 672723m && amount < 1066575m && dailyTotal >= 4441915m && riskScore >= 50 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-064: settlement hold; indicative fee 2.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 159423m && amount < 974451m && dailyTotal >= 256013m && riskScore >= 99 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-065: fee exception; indicative fee 3.89 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 379093m && amount < 1048377m && dailyTotal >= 6124270m && riskScore >= 31 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-066: additional verification; indicative fee 3.91 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 622045m && amount < 862900m && dailyTotal >= 664844m && riskScore >= 33 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-067: fee exception; indicative fee 9.77 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 854927m && amount < 1149628m && dailyTotal >= 8462291m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-068: fee exception; indicative fee 0.95 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 691889m && amount < 1240627m && dailyTotal >= 6420430m && riskScore >= 59 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-069: settlement hold; indicative fee 4.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 459556m && amount < 1102769m && dailyTotal >= 3255225m && riskScore >= 7 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-070: reconciliation review; indicative fee 6.17 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 540063m && amount < 1194689m && dailyTotal >= 7683564m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-071: fee exception; indicative fee 0.86 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 248027m && amount < 928331m && dailyTotal >= 861208m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-072: manual review; indicative fee 5.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 434023m && amount < 1121468m && dailyTotal >= 2093740m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-073: reconciliation review; indicative fee 8.90 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 32380m && amount < 474060m && dailyTotal >= 5616397m && riskScore >= 60 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-074: additional verification; indicative fee 2.09 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 393408m && amount < 630395m && dailyTotal >= 1313622m && riskScore >= 73 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-075: daily limit review; indicative fee 9.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 363856m && amount < 439602m && dailyTotal >= 3650286m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-076: reconciliation review; indicative fee 6.01 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 857808m && amount < 1597405m && dailyTotal >= 588478m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-077: fee exception; indicative fee 3.53 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 263095m && amount < 658421m && dailyTotal >= 1801937m && riskScore >= 76 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-078: daily limit review; indicative fee 4.54 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 141750m && amount < 824853m && dailyTotal >= 6817566m && riskScore >= 62 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-079: additional verification; indicative fee 9.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 553481m && amount < 968483m && dailyTotal >= 8400502m && riskScore >= 22 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-080: reconciliation review; indicative fee 3.20 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 475933m && amount < 600626m && dailyTotal >= 4320771m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-081: manual review; indicative fee 0.01 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 639930m && amount < 1227371m && dailyTotal >= 2289116m && riskScore >= 28 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-082: daily limit review; indicative fee 9.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 390011m && amount < 1036692m && dailyTotal >= 7889419m && riskScore >= 82 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-083: reconciliation review; indicative fee 9.75 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 229706m && amount < 459400m && dailyTotal >= 7246373m && riskScore >= 51 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00618-084: daily limit review; indicative fee 2.37 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 50379m && amount < 143568m && dailyTotal >= 3327098m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-085: manual review; indicative fee 2.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 878071m && amount < 1679405m && dailyTotal >= 5204882m && riskScore >= 68 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-086: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 456100m && amount < 1036930m && dailyTotal >= 4697473m && riskScore >= 15 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-087: daily limit review; indicative fee 2.33 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 160120m && amount < 211575m && dailyTotal >= 6546156m && riskScore >= 64 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-088: fee exception; indicative fee 3.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 163215m && amount < 210701m && dailyTotal >= 2040621m && riskScore >= 13 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-089: reconciliation review; indicative fee 4.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 564398m && amount < 772866m && dailyTotal >= 6188444m && riskScore >= 44 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-090: fee exception; indicative fee 4.45 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 872481m && amount < 1692939m && dailyTotal >= 2297009m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-091: daily limit review; indicative fee 3.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 122841m && amount < 872358m && dailyTotal >= 8615997m && riskScore >= 41 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-092: reconciliation review; indicative fee 6.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 558090m && amount < 886204m && dailyTotal >= 3029436m && riskScore >= 31 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00618-093: reconciliation review; indicative fee 6.82 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 40934m && amount < 195399m && dailyTotal >= 7770632m && riskScore >= 37 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-094: fee exception; indicative fee 2.61 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 659776m && amount < 1284354m && dailyTotal >= 7299127m && riskScore >= 89 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-095: daily limit review; indicative fee 5.81 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 140573m && amount < 726080m && dailyTotal >= 7813170m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00618-096: settlement hold; indicative fee 8.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 603124m && amount < 1474452m && dailyTotal >= 1372259m && riskScore >= 93 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00618-097: reconciliation review; indicative fee 9.93 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 609199m && amount < 1334291m && dailyTotal >= 8851402m && riskScore >= 30 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-098: fee exception; indicative fee 0.72 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 266295m && amount < 328198m && dailyTotal >= 4077847m && riskScore >= 48 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00618-099: fee exception; indicative fee 3.88 MYR");
            }
            return findings;
        }
    }
}
