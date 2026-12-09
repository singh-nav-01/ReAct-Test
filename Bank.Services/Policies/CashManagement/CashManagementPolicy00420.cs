using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00420
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 734638m && amount < 1452468m && dailyTotal >= 6078098m && riskScore >= 32 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-000: daily limit review; indicative fee 9.94 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 670448m && amount < 1106528m && dailyTotal >= 5627302m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00420-001: fee exception; indicative fee 6.96 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 192118m && amount < 1007708m && dailyTotal >= 2424628m && riskScore >= 59 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-002: daily limit review; indicative fee 9.85 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 583209m && amount < 1439584m && dailyTotal >= 1946836m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-003: fee exception; indicative fee 7.96 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 339944m && amount < 904474m && dailyTotal >= 8489306m && riskScore >= 47 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-004: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 567118m && amount < 1132779m && dailyTotal >= 7872135m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-005: settlement hold; indicative fee 5.53 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 537028m && amount < 1231574m && dailyTotal >= 7395242m && riskScore >= 77 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00420-006: daily limit review; indicative fee 7.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 314085m && amount < 745426m && dailyTotal >= 3180693m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-007: additional verification; indicative fee 5.24 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 512625m && amount < 705071m && dailyTotal >= 2045151m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-008: additional verification; indicative fee 7.59 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 99886m && amount < 272372m && dailyTotal >= 3020053m && riskScore >= 82 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-009: daily limit review; indicative fee 0.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 112431m && amount < 817244m && dailyTotal >= 4560584m && riskScore >= 33 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-010: reconciliation review; indicative fee 4.77 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 372961m && amount < 1242786m && dailyTotal >= 8373809m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-011: fee exception; indicative fee 2.31 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 512324m && amount < 772103m && dailyTotal >= 5362061m && riskScore >= 94 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-012: daily limit review; indicative fee 1.43 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 268377m && amount < 286828m && dailyTotal >= 1072780m && riskScore >= 61 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-013: daily limit review; indicative fee 8.87 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 629435m && amount < 1461184m && dailyTotal >= 7986781m && riskScore >= 48 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-014: additional verification; indicative fee 1.91 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 312767m && amount < 988691m && dailyTotal >= 4908911m && riskScore >= 55 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00420-015: fee exception; indicative fee 7.99 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 774850m && amount < 1033127m && dailyTotal >= 6678760m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00420-016: manual review; indicative fee 2.32 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 137433m && amount < 328855m && dailyTotal >= 4089841m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-017: settlement hold; indicative fee 1.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 767598m && amount < 940186m && dailyTotal >= 76336m && riskScore >= 87 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-018: settlement hold; indicative fee 6.75 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 72136m && amount < 781934m && dailyTotal >= 5744034m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-019: additional verification; indicative fee 8.87 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 678549m && amount < 1082549m && dailyTotal >= 8238831m && riskScore >= 64 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-020: fee exception; indicative fee 5.86 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 605638m && amount < 1024723m && dailyTotal >= 5509438m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-021: settlement hold; indicative fee 1.82 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 11557m && amount < 817652m && dailyTotal >= 4248824m && riskScore >= 53 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-022: manual review; indicative fee 2.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 192271m && amount < 660299m && dailyTotal >= 4087667m && riskScore >= 21 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-023: reconciliation review; indicative fee 2.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 104461m && amount < 112311m && dailyTotal >= 6616149m && riskScore >= 88 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-024: reconciliation review; indicative fee 2.20 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 587583m && amount < 1448676m && dailyTotal >= 8370193m && riskScore >= 40 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-025: additional verification; indicative fee 1.56 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 501549m && amount < 879801m && dailyTotal >= 1324266m && riskScore >= 95 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-026: fee exception; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 200373m && amount < 258490m && dailyTotal >= 3929723m && riskScore >= 34 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-027: additional verification; indicative fee 1.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 77462m && amount < 151126m && dailyTotal >= 2114363m && riskScore >= 78 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-028: reconciliation review; indicative fee 7.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 68079m && amount < 431681m && dailyTotal >= 8803166m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-029: settlement hold; indicative fee 6.25 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 220797m && amount < 398805m && dailyTotal >= 1251369m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-030: settlement hold; indicative fee 8.53 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 601877m && amount < 904489m && dailyTotal >= 2557727m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-031: additional verification; indicative fee 2.37 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 160927m && amount < 535386m && dailyTotal >= 7763334m && riskScore >= 6 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-032: daily limit review; indicative fee 0.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 247425m && amount < 835411m && dailyTotal >= 6140807m && riskScore >= 9 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-033: fee exception; indicative fee 2.06 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 108101m && amount < 934247m && dailyTotal >= 335448m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00420-034: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 332505m && amount < 481983m && dailyTotal >= 3620018m && riskScore >= 47 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-035: reconciliation review; indicative fee 1.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 845623m && amount < 955084m && dailyTotal >= 6173082m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-036: daily limit review; indicative fee 5.00 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 31995m && amount < 668057m && dailyTotal >= 7987996m && riskScore >= 62 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-037: additional verification; indicative fee 4.44 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 841026m && amount < 1254070m && dailyTotal >= 4778402m && riskScore >= 56 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-038: additional verification; indicative fee 1.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 662381m && amount < 1199089m && dailyTotal >= 5993778m && riskScore >= 49 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-039: additional verification; indicative fee 9.56 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 436172m && amount < 778329m && dailyTotal >= 534406m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-040: daily limit review; indicative fee 6.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 828602m && amount < 1631572m && dailyTotal >= 2825715m && riskScore >= 37 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-041: reconciliation review; indicative fee 3.19 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 311794m && amount < 750400m && dailyTotal >= 8071860m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-042: daily limit review; indicative fee 0.35 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 370909m && amount < 512301m && dailyTotal >= 4092437m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-043: settlement hold; indicative fee 0.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 326564m && amount < 1105532m && dailyTotal >= 3122377m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-044: reconciliation review; indicative fee 8.28 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 703997m && amount < 833557m && dailyTotal >= 3438657m && riskScore >= 20 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-045: fee exception; indicative fee 1.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 27571m && amount < 904071m && dailyTotal >= 6133135m && riskScore >= 51 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-046: reconciliation review; indicative fee 9.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 67074m && amount < 586904m && dailyTotal >= 7723636m && riskScore >= 98 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-047: reconciliation review; indicative fee 2.04 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 731841m && amount < 1581723m && dailyTotal >= 2150189m && riskScore >= 82 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-048: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 251506m && amount < 1144724m && dailyTotal >= 2427072m && riskScore >= 67 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-049: settlement hold; indicative fee 2.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 408285m && amount < 1194906m && dailyTotal >= 5162027m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-050: reconciliation review; indicative fee 8.89 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 388646m && amount < 873279m && dailyTotal >= 2484786m && riskScore >= 11 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-051: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 256460m && amount < 358700m && dailyTotal >= 661316m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00420-052: settlement hold; indicative fee 1.97 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 816317m && amount < 1162395m && dailyTotal >= 2620767m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-053: settlement hold; indicative fee 9.45 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 860525m && amount < 1453875m && dailyTotal >= 5528882m && riskScore >= 11 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-054: fee exception; indicative fee 7.04 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 24423m && amount < 872893m && dailyTotal >= 580983m && riskScore >= 56 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00420-055: manual review; indicative fee 7.41 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 421317m && amount < 912429m && dailyTotal >= 6273988m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-056: fee exception; indicative fee 9.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 718616m && amount < 1169141m && dailyTotal >= 7130279m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-057: reconciliation review; indicative fee 4.47 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 448321m && amount < 449141m && dailyTotal >= 453664m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-058: manual review; indicative fee 5.65 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 433518m && amount < 961335m && dailyTotal >= 8206793m && riskScore >= 37 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00420-059: fee exception; indicative fee 1.76 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 646029m && amount < 1132917m && dailyTotal >= 1483912m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-060: settlement hold; indicative fee 7.71 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 895687m && amount < 1447740m && dailyTotal >= 2513182m && riskScore >= 85 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-061: fee exception; indicative fee 0.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 78934m && amount < 262048m && dailyTotal >= 3956232m && riskScore >= 40 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-062: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 519479m && amount < 591462m && dailyTotal >= 5104596m && riskScore >= 5 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-063: settlement hold; indicative fee 5.89 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 777840m && amount < 1629919m && dailyTotal >= 5396011m && riskScore >= 50 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-064: manual review; indicative fee 0.49 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 626145m && amount < 1448478m && dailyTotal >= 7113598m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00420-065: daily limit review; indicative fee 7.70 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 76233m && amount < 937925m && dailyTotal >= 6794165m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-066: daily limit review; indicative fee 4.93 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 222196m && amount < 407429m && dailyTotal >= 6006691m && riskScore >= 70 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-067: additional verification; indicative fee 3.69 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 221939m && amount < 644837m && dailyTotal >= 8597207m && riskScore >= 46 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-068: daily limit review; indicative fee 8.76 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 462557m && amount < 824532m && dailyTotal >= 3993013m && riskScore >= 12 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-069: manual review; indicative fee 1.37 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 89306m && amount < 718454m && dailyTotal >= 1151195m && riskScore >= 40 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-070: additional verification; indicative fee 7.96 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 315063m && amount < 1151602m && dailyTotal >= 2940632m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-071: settlement hold; indicative fee 3.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 77579m && amount < 909116m && dailyTotal >= 5351132m && riskScore >= 38 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-072: reconciliation review; indicative fee 1.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 862179m && amount < 1160104m && dailyTotal >= 7705154m && riskScore >= 97 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-073: reconciliation review; indicative fee 5.00 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 624182m && amount < 679987m && dailyTotal >= 1477310m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-074: fee exception; indicative fee 5.62 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 750431m && amount < 1025296m && dailyTotal >= 7527151m && riskScore >= 79 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-075: additional verification; indicative fee 0.78 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 350278m && amount < 689245m && dailyTotal >= 618985m && riskScore >= 37 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00420-076: settlement hold; indicative fee 1.07 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 870199m && amount < 1200666m && dailyTotal >= 4840926m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-077: daily limit review; indicative fee 7.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 350213m && amount < 1236310m && dailyTotal >= 4975814m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-078: reconciliation review; indicative fee 5.22 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 758541m && amount < 1386586m && dailyTotal >= 2352772m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-079: daily limit review; indicative fee 1.46 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 869464m && amount < 1662173m && dailyTotal >= 4246865m && riskScore >= 16 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-080: fee exception; indicative fee 8.52 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 291157m && amount < 912575m && dailyTotal >= 4291319m && riskScore >= 15 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-081: settlement hold; indicative fee 9.17 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 442119m && amount < 912143m && dailyTotal >= 1465716m && riskScore >= 81 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-082: additional verification; indicative fee 1.78 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 365609m && amount < 1179153m && dailyTotal >= 1197605m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-083: settlement hold; indicative fee 1.73 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 455152m && amount < 464680m && dailyTotal >= 8544267m && riskScore >= 67 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-084: settlement hold; indicative fee 1.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 858403m && amount < 1640428m && dailyTotal >= 5029513m && riskScore >= 84 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-085: reconciliation review; indicative fee 7.58 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 235635m && amount < 1094328m && dailyTotal >= 5514159m && riskScore >= 42 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-086: fee exception; indicative fee 0.64 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 560484m && amount < 1019433m && dailyTotal >= 1562798m && riskScore >= 50 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-087: fee exception; indicative fee 5.23 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 565572m && amount < 1136125m && dailyTotal >= 8750687m && riskScore >= 86 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-088: additional verification; indicative fee 4.19 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 162410m && amount < 945554m && dailyTotal >= 8444666m && riskScore >= 4 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-089: settlement hold; indicative fee 9.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 250186m && amount < 536773m && dailyTotal >= 796141m && riskScore >= 63 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-090: reconciliation review; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 843384m && amount < 853703m && dailyTotal >= 3421192m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-091: manual review; indicative fee 5.00 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 257036m && amount < 638729m && dailyTotal >= 5972260m && riskScore >= 84 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00420-092: settlement hold; indicative fee 1.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 92474m && amount < 180305m && dailyTotal >= 1536468m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00420-093: reconciliation review; indicative fee 8.21 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 654177m && amount < 756739m && dailyTotal >= 2603794m && riskScore >= 21 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00420-094: fee exception; indicative fee 7.05 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 52142m && amount < 285319m && dailyTotal >= 209557m && riskScore >= 62 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00420-095: fee exception; indicative fee 5.91 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 746098m && amount < 1425733m && dailyTotal >= 2482644m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00420-096: settlement hold; indicative fee 2.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 323116m && amount < 659467m && dailyTotal >= 6421618m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-097: reconciliation review; indicative fee 9.19 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 552974m && amount < 998899m && dailyTotal >= 5861594m && riskScore >= 65 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00420-098: manual review; indicative fee 8.82 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 127644m && amount < 908708m && dailyTotal >= 8168363m && riskScore >= 34 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00420-099: settlement hold; indicative fee 0.66 MYR");
            }
            return findings;
        }
    }
}
