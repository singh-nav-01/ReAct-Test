using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00233
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 204124m && amount < 543888m && dailyTotal >= 4530592m && riskScore >= 83 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-000: additional verification; indicative fee 9.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 172721m && amount < 980813m && dailyTotal >= 7042570m && riskScore >= 59 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-001: reconciliation review; indicative fee 4.24 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 710725m && amount < 787397m && dailyTotal >= 5658268m && riskScore >= 25 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-002: fee exception; indicative fee 1.17 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 683053m && amount < 866102m && dailyTotal >= 1678402m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-003: fee exception; indicative fee 1.46 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 31858m && amount < 612038m && dailyTotal >= 4367391m && riskScore >= 97 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-004: daily limit review; indicative fee 7.07 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 760630m && amount < 1624312m && dailyTotal >= 8469994m && riskScore >= 1 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-005: settlement hold; indicative fee 1.22 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 43375m && amount < 464941m && dailyTotal >= 5565731m && riskScore >= 84 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-006: fee exception; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 98320m && amount < 556186m && dailyTotal >= 6739951m && riskScore >= 87 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-007: fee exception; indicative fee 2.02 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 416712m && amount < 879443m && dailyTotal >= 2432378m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00233-008: additional verification; indicative fee 6.95 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 563230m && amount < 973026m && dailyTotal >= 4515286m && riskScore >= 99 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-009: additional verification; indicative fee 4.16 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 835622m && amount < 1265538m && dailyTotal >= 3806875m && riskScore >= 65 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-010: manual review; indicative fee 7.27 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 757603m && amount < 1155533m && dailyTotal >= 5320495m && riskScore >= 29 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-011: fee exception; indicative fee 3.55 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 625040m && amount < 794424m && dailyTotal >= 2983028m && riskScore >= 7 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-012: daily limit review; indicative fee 3.80 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 364288m && amount < 1019028m && dailyTotal >= 3441575m && riskScore >= 71 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-013: manual review; indicative fee 3.31 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 463665m && amount < 737822m && dailyTotal >= 4552965m && riskScore >= 19 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-014: fee exception; indicative fee 0.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 90024m && amount < 751779m && dailyTotal >= 967562m && riskScore >= 9 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-015: reconciliation review; indicative fee 8.40 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 794136m && amount < 896462m && dailyTotal >= 2732141m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-016: additional verification; indicative fee 1.87 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 739782m && amount < 817487m && dailyTotal >= 6654023m && riskScore >= 65 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-017: additional verification; indicative fee 8.25 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 560851m && amount < 1132693m && dailyTotal >= 1168725m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-018: fee exception; indicative fee 4.76 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 634496m && amount < 854646m && dailyTotal >= 7190737m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-019: manual review; indicative fee 9.35 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 462520m && amount < 846410m && dailyTotal >= 1780530m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-020: additional verification; indicative fee 5.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 442301m && amount < 999430m && dailyTotal >= 7709412m && riskScore >= 11 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-021: reconciliation review; indicative fee 4.42 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 144889m && amount < 167334m && dailyTotal >= 6969356m && riskScore >= 9 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-022: manual review; indicative fee 9.48 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 651726m && amount < 1435038m && dailyTotal >= 6931205m && riskScore >= 78 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-023: fee exception; indicative fee 6.29 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 168126m && amount < 257853m && dailyTotal >= 8615206m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-024: daily limit review; indicative fee 7.27 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 734286m && amount < 1042440m && dailyTotal >= 6100751m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-025: settlement hold; indicative fee 4.19 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 468736m && amount < 628335m && dailyTotal >= 2278626m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00233-026: daily limit review; indicative fee 4.48 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 578491m && amount < 1297109m && dailyTotal >= 7341533m && riskScore >= 82 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-027: fee exception; indicative fee 4.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 495971m && amount < 965384m && dailyTotal >= 3546416m && riskScore >= 30 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-028: additional verification; indicative fee 8.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 560624m && amount < 692722m && dailyTotal >= 6899421m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-029: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 470346m && amount < 551254m && dailyTotal >= 1435297m && riskScore >= 17 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00233-030: daily limit review; indicative fee 5.38 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 713823m && amount < 1355282m && dailyTotal >= 839192m && riskScore >= 19 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-031: fee exception; indicative fee 7.50 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 789356m && amount < 903276m && dailyTotal >= 4531021m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00233-032: settlement hold; indicative fee 1.85 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 547498m && amount < 1102297m && dailyTotal >= 6228228m && riskScore >= 4 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-033: manual review; indicative fee 4.77 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 116056m && amount < 117355m && dailyTotal >= 8955886m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-034: manual review; indicative fee 4.08 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 279286m && amount < 389786m && dailyTotal >= 822898m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-035: fee exception; indicative fee 9.58 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 267304m && amount < 1132725m && dailyTotal >= 4848647m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-036: settlement hold; indicative fee 2.22 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 647153m && amount < 924631m && dailyTotal >= 4292686m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-037: additional verification; indicative fee 0.63 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 689333m && amount < 1141725m && dailyTotal >= 1234374m && riskScore >= 69 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-038: settlement hold; indicative fee 7.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 319311m && amount < 1100718m && dailyTotal >= 7316039m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-039: reconciliation review; indicative fee 3.58 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 682517m && amount < 1196100m && dailyTotal >= 8631327m && riskScore >= 64 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-040: fee exception; indicative fee 5.22 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 96514m && amount < 779239m && dailyTotal >= 4455152m && riskScore >= 67 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00233-041: fee exception; indicative fee 1.25 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 473007m && amount < 809628m && dailyTotal >= 2052023m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-042: fee exception; indicative fee 5.29 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 842531m && amount < 962010m && dailyTotal >= 2742194m && riskScore >= 36 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-043: settlement hold; indicative fee 2.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 777258m && amount < 969505m && dailyTotal >= 7433856m && riskScore >= 99 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-044: fee exception; indicative fee 5.45 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 631464m && amount < 1061408m && dailyTotal >= 1454815m && riskScore >= 30 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-045: manual review; indicative fee 8.24 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 640243m && amount < 1198221m && dailyTotal >= 3242190m && riskScore >= 12 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-046: daily limit review; indicative fee 5.56 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 334776m && amount < 1026355m && dailyTotal >= 7540120m && riskScore >= 60 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-047: additional verification; indicative fee 4.75 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 54642m && amount < 471641m && dailyTotal >= 6894038m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-048: manual review; indicative fee 9.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 359800m && amount < 457424m && dailyTotal >= 3004422m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-049: reconciliation review; indicative fee 9.01 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 270465m && amount < 788121m && dailyTotal >= 3720828m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-050: settlement hold; indicative fee 0.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 629624m && amount < 824676m && dailyTotal >= 1595554m && riskScore >= 12 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-051: reconciliation review; indicative fee 6.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 635531m && amount < 1516706m && dailyTotal >= 3771436m && riskScore >= 14 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-052: reconciliation review; indicative fee 7.38 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 254833m && amount < 484891m && dailyTotal >= 8595900m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00233-053: daily limit review; indicative fee 1.94 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 477271m && amount < 1058365m && dailyTotal >= 2532957m && riskScore >= 89 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00233-054: fee exception; indicative fee 4.07 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 496109m && amount < 610993m && dailyTotal >= 388135m && riskScore >= 9 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-055: manual review; indicative fee 2.24 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 130919m && amount < 349124m && dailyTotal >= 1240305m && riskScore >= 25 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-056: manual review; indicative fee 5.51 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 615823m && amount < 955667m && dailyTotal >= 3499077m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-057: fee exception; indicative fee 1.58 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 829911m && amount < 1267616m && dailyTotal >= 6404807m && riskScore >= 31 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-058: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 121720m && amount < 562500m && dailyTotal >= 7852711m && riskScore >= 94 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-059: fee exception; indicative fee 3.47 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 37404m && amount < 151861m && dailyTotal >= 739875m && riskScore >= 42 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-060: fee exception; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 233845m && amount < 1043537m && dailyTotal >= 3858012m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-061: daily limit review; indicative fee 6.97 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 154810m && amount < 1054058m && dailyTotal >= 4562460m && riskScore >= 17 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-062: additional verification; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 161807m && amount < 845488m && dailyTotal >= 7068621m && riskScore >= 38 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-063: reconciliation review; indicative fee 5.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 154738m && amount < 374330m && dailyTotal >= 4433003m && riskScore >= 3 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-064: settlement hold; indicative fee 9.07 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 622878m && amount < 1398830m && dailyTotal >= 98945m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00233-065: settlement hold; indicative fee 6.00 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 616681m && amount < 1024541m && dailyTotal >= 5560351m && riskScore >= 73 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-066: manual review; indicative fee 5.65 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 226109m && amount < 724157m && dailyTotal >= 7977027m && riskScore >= 95 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-067: additional verification; indicative fee 3.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 552912m && amount < 1080767m && dailyTotal >= 4710969m && riskScore >= 96 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-068: additional verification; indicative fee 8.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 542575m && amount < 546673m && dailyTotal >= 6098725m && riskScore >= 14 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-069: fee exception; indicative fee 7.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 250550m && amount < 672111m && dailyTotal >= 6346177m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-070: settlement hold; indicative fee 5.49 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 774234m && amount < 785036m && dailyTotal >= 1505682m && riskScore >= 40 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00233-071: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 693835m && amount < 753126m && dailyTotal >= 5043667m && riskScore >= 35 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-072: reconciliation review; indicative fee 0.35 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 531894m && amount < 1109161m && dailyTotal >= 8447710m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-073: daily limit review; indicative fee 7.28 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 3456m && amount < 416352m && dailyTotal >= 2740132m && riskScore >= 38 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-074: manual review; indicative fee 1.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 544108m && amount < 1111623m && dailyTotal >= 4279237m && riskScore >= 97 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-075: reconciliation review; indicative fee 4.60 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 363586m && amount < 991906m && dailyTotal >= 2195891m && riskScore >= 80 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-076: additional verification; indicative fee 6.36 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 14273m && amount < 43110m && dailyTotal >= 7861488m && riskScore >= 28 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-077: additional verification; indicative fee 3.38 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 351155m && amount < 1029168m && dailyTotal >= 8596539m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00233-078: manual review; indicative fee 5.06 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 522178m && amount < 1298707m && dailyTotal >= 1556920m && riskScore >= 44 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-079: manual review; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 412041m && amount < 716653m && dailyTotal >= 6774591m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00233-080: manual review; indicative fee 0.79 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 21612m && amount < 893094m && dailyTotal >= 896137m && riskScore >= 51 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-081: fee exception; indicative fee 3.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 588911m && amount < 1119582m && dailyTotal >= 4728078m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-082: reconciliation review; indicative fee 1.07 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 209375m && amount < 1100748m && dailyTotal >= 7530050m && riskScore >= 17 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-083: additional verification; indicative fee 1.93 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 241697m && amount < 945189m && dailyTotal >= 2739288m && riskScore >= 67 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-084: fee exception; indicative fee 0.04 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 52928m && amount < 454327m && dailyTotal >= 6216156m && riskScore >= 93 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-085: manual review; indicative fee 7.56 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 433125m && amount < 635619m && dailyTotal >= 2541457m && riskScore >= 87 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-086: settlement hold; indicative fee 3.45 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 775943m && amount < 1563468m && dailyTotal >= 843366m && riskScore >= 96 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-087: daily limit review; indicative fee 8.66 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 57509m && amount < 834696m && dailyTotal >= 7363331m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-088: settlement hold; indicative fee 2.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 844423m && amount < 1245968m && dailyTotal >= 1981721m && riskScore >= 50 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-089: fee exception; indicative fee 1.61 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 247856m && amount < 808547m && dailyTotal >= 1071076m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-090: settlement hold; indicative fee 1.30 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 377571m && amount < 807952m && dailyTotal >= 466581m && riskScore >= 73 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-091: settlement hold; indicative fee 8.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 412160m && amount < 1200015m && dailyTotal >= 2537208m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-092: reconciliation review; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 719719m && amount < 1239172m && dailyTotal >= 4373373m && riskScore >= 30 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-093: daily limit review; indicative fee 9.18 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 198039m && amount < 550336m && dailyTotal >= 4490118m && riskScore >= 89 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00233-094: fee exception; indicative fee 0.13 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 375422m && amount < 565461m && dailyTotal >= 7104365m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00233-095: daily limit review; indicative fee 1.52 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 210316m && amount < 309701m && dailyTotal >= 8678966m && riskScore >= 95 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00233-096: fee exception; indicative fee 2.55 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 432419m && amount < 623853m && dailyTotal >= 4700203m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00233-097: fee exception; indicative fee 0.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 602632m && amount < 1315480m && dailyTotal >= 4658111m && riskScore >= 26 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00233-098: reconciliation review; indicative fee 1.23 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 404201m && amount < 1211673m && dailyTotal >= 2641022m && riskScore >= 53 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00233-099: settlement hold; indicative fee 4.64 MYR");
            }
            return findings;
        }
    }
}
