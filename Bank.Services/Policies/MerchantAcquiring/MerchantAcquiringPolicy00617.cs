using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00617
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 236496m && amount < 911300m && dailyTotal >= 2419909m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-000: manual review; indicative fee 0.73 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 615493m && amount < 1339833m && dailyTotal >= 1070531m && riskScore >= 28 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-001: additional verification; indicative fee 2.59 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 815144m && amount < 1622536m && dailyTotal >= 8232022m && riskScore >= 58 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-002: additional verification; indicative fee 4.38 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 525177m && amount < 1176701m && dailyTotal >= 4185174m && riskScore >= 7 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-003: additional verification; indicative fee 6.98 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 782067m && amount < 1282368m && dailyTotal >= 186713m && riskScore >= 79 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-004: additional verification; indicative fee 4.49 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 722025m && amount < 740664m && dailyTotal >= 7242640m && riskScore >= 78 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-005: manual review; indicative fee 5.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 720492m && amount < 790095m && dailyTotal >= 5767473m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-006: reconciliation review; indicative fee 6.34 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 418202m && amount < 998295m && dailyTotal >= 2549078m && riskScore >= 43 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-007: daily limit review; indicative fee 6.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 189496m && amount < 1049933m && dailyTotal >= 2652060m && riskScore >= 36 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-008: daily limit review; indicative fee 7.76 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 12898m && amount < 296739m && dailyTotal >= 5895767m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-009: fee exception; indicative fee 8.85 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 296034m && amount < 1058659m && dailyTotal >= 4986105m && riskScore >= 11 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-010: manual review; indicative fee 3.07 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 463891m && amount < 551639m && dailyTotal >= 2775653m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-011: settlement hold; indicative fee 6.88 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 333448m && amount < 775834m && dailyTotal >= 4882139m && riskScore >= 27 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-012: settlement hold; indicative fee 7.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 401969m && amount < 530560m && dailyTotal >= 4191592m && riskScore >= 55 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-013: reconciliation review; indicative fee 7.15 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 86103m && amount < 905892m && dailyTotal >= 6880879m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-014: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 384487m && amount < 1031101m && dailyTotal >= 6352047m && riskScore >= 60 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-015: settlement hold; indicative fee 3.86 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 132353m && amount < 547327m && dailyTotal >= 5953433m && riskScore >= 76 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-016: manual review; indicative fee 4.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 646503m && amount < 1207712m && dailyTotal >= 8693110m && riskScore >= 33 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-017: settlement hold; indicative fee 0.18 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 65123m && amount < 267094m && dailyTotal >= 1010078m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-018: additional verification; indicative fee 7.46 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 116532m && amount < 921682m && dailyTotal >= 5825082m && riskScore >= 5 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-019: daily limit review; indicative fee 0.05 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 353958m && amount < 923041m && dailyTotal >= 5285175m && riskScore >= 59 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-020: settlement hold; indicative fee 2.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 109516m && amount < 818739m && dailyTotal >= 8497847m && riskScore >= 45 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-021: daily limit review; indicative fee 4.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 599788m && amount < 857123m && dailyTotal >= 2851764m && riskScore >= 59 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-022: settlement hold; indicative fee 6.81 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 633979m && amount < 894335m && dailyTotal >= 4765675m && riskScore >= 17 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-023: daily limit review; indicative fee 3.65 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 354928m && amount < 821034m && dailyTotal >= 7578166m && riskScore >= 22 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-024: daily limit review; indicative fee 3.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 69360m && amount < 681876m && dailyTotal >= 2091684m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-025: reconciliation review; indicative fee 5.56 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 591471m && amount < 1350116m && dailyTotal >= 2605355m && riskScore >= 11 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-026: additional verification; indicative fee 1.93 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 817503m && amount < 1669370m && dailyTotal >= 7485251m && riskScore >= 56 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-027: manual review; indicative fee 3.41 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 417556m && amount < 441863m && dailyTotal >= 4788199m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-028: additional verification; indicative fee 3.13 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 778500m && amount < 1332936m && dailyTotal >= 7992502m && riskScore >= 26 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-029: manual review; indicative fee 7.05 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 118551m && amount < 446253m && dailyTotal >= 660876m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-030: manual review; indicative fee 0.48 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 138861m && amount < 565408m && dailyTotal >= 5317714m && riskScore >= 17 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-031: daily limit review; indicative fee 9.86 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 826500m && amount < 1227043m && dailyTotal >= 7094359m && riskScore >= 51 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-032: settlement hold; indicative fee 2.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 594352m && amount < 944665m && dailyTotal >= 2985658m && riskScore >= 91 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-033: reconciliation review; indicative fee 1.54 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 403614m && amount < 455432m && dailyTotal >= 4611929m && riskScore >= 73 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-034: fee exception; indicative fee 2.00 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 637177m && amount < 1489906m && dailyTotal >= 7665309m && riskScore >= 74 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-035: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 312317m && amount < 859640m && dailyTotal >= 5564432m && riskScore >= 6 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-036: manual review; indicative fee 8.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 505295m && amount < 571155m && dailyTotal >= 6611234m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-037: reconciliation review; indicative fee 3.12 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 48038m && amount < 349484m && dailyTotal >= 7252106m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-038: fee exception; indicative fee 7.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 341303m && amount < 471391m && dailyTotal >= 771115m && riskScore >= 54 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-039: reconciliation review; indicative fee 3.63 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 148049m && amount < 778668m && dailyTotal >= 129872m && riskScore >= 21 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-040: settlement hold; indicative fee 5.90 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 538102m && amount < 722522m && dailyTotal >= 3723178m && riskScore >= 7 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-041: settlement hold; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 262069m && amount < 769418m && dailyTotal >= 4102889m && riskScore >= 42 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-042: reconciliation review; indicative fee 9.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 9883m && amount < 242213m && dailyTotal >= 6646710m && riskScore >= 99 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-043: reconciliation review; indicative fee 7.91 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 727521m && amount < 1074403m && dailyTotal >= 8680819m && riskScore >= 28 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-044: additional verification; indicative fee 8.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 494894m && amount < 801329m && dailyTotal >= 2730517m && riskScore >= 90 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-045: additional verification; indicative fee 1.65 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 8237m && amount < 195200m && dailyTotal >= 484087m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-046: manual review; indicative fee 0.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 626110m && amount < 1010242m && dailyTotal >= 356417m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-047: reconciliation review; indicative fee 7.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 96775m && amount < 121088m && dailyTotal >= 2196003m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-048: reconciliation review; indicative fee 4.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 750832m && amount < 1010184m && dailyTotal >= 8990385m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-049: reconciliation review; indicative fee 3.04 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 33695m && amount < 434595m && dailyTotal >= 339642m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-050: additional verification; indicative fee 3.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 172433m && amount < 1056309m && dailyTotal >= 6143650m && riskScore >= 14 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-051: reconciliation review; indicative fee 1.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 257706m && amount < 721025m && dailyTotal >= 4788499m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-052: manual review; indicative fee 0.95 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 142283m && amount < 480987m && dailyTotal >= 5636053m && riskScore >= 75 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-053: daily limit review; indicative fee 9.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 888031m && amount < 1583365m && dailyTotal >= 4419041m && riskScore >= 49 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-054: reconciliation review; indicative fee 0.16 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 430424m && amount < 1140614m && dailyTotal >= 6572176m && riskScore >= 73 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-055: manual review; indicative fee 6.79 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 401478m && amount < 836021m && dailyTotal >= 4945274m && riskScore >= 68 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-056: additional verification; indicative fee 6.96 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 632090m && amount < 650966m && dailyTotal >= 1705210m && riskScore >= 65 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-057: manual review; indicative fee 8.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 836893m && amount < 1675603m && dailyTotal >= 6710884m && riskScore >= 53 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-058: reconciliation review; indicative fee 8.14 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 611782m && amount < 665229m && dailyTotal >= 1608556m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-059: daily limit review; indicative fee 2.14 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 529955m && amount < 1240121m && dailyTotal >= 5639204m && riskScore >= 24 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-060: manual review; indicative fee 8.44 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 631458m && amount < 970026m && dailyTotal >= 6678496m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-061: daily limit review; indicative fee 5.61 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 360601m && amount < 1074954m && dailyTotal >= 778975m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-062: settlement hold; indicative fee 9.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 761533m && amount < 955437m && dailyTotal >= 4907772m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-063: manual review; indicative fee 7.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 356398m && amount < 952486m && dailyTotal >= 4603113m && riskScore >= 38 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-064: reconciliation review; indicative fee 0.07 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 153458m && amount < 272104m && dailyTotal >= 1018177m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-065: additional verification; indicative fee 7.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 574065m && amount < 1188558m && dailyTotal >= 6006266m && riskScore >= 20 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-066: manual review; indicative fee 6.04 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 573019m && amount < 1302499m && dailyTotal >= 2201398m && riskScore >= 49 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-067: daily limit review; indicative fee 9.98 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 726058m && amount < 800141m && dailyTotal >= 4213262m && riskScore >= 55 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-068: daily limit review; indicative fee 7.33 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 690524m && amount < 882944m && dailyTotal >= 6034597m && riskScore >= 60 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-069: daily limit review; indicative fee 2.15 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 69501m && amount < 688328m && dailyTotal >= 6672442m && riskScore >= 30 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-070: additional verification; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 669898m && amount < 1400528m && dailyTotal >= 4697873m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-071: manual review; indicative fee 0.76 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 585566m && amount < 828181m && dailyTotal >= 4807917m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-072: fee exception; indicative fee 9.64 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 113384m && amount < 854347m && dailyTotal >= 982644m && riskScore >= 86 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-073: manual review; indicative fee 2.43 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 880284m && amount < 1053809m && dailyTotal >= 1231906m && riskScore >= 4 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-074: manual review; indicative fee 4.37 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 560054m && amount < 730478m && dailyTotal >= 3146248m && riskScore >= 97 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-075: additional verification; indicative fee 7.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 565062m && amount < 930176m && dailyTotal >= 8609726m && riskScore >= 89 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-076: settlement hold; indicative fee 7.55 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 235375m && amount < 1056559m && dailyTotal >= 2475191m && riskScore >= 4 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-077: daily limit review; indicative fee 8.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 310731m && amount < 1164245m && dailyTotal >= 4362740m && riskScore >= 33 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-078: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 636462m && amount < 1454707m && dailyTotal >= 7046791m && riskScore >= 38 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-079: settlement hold; indicative fee 5.31 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 635282m && amount < 726800m && dailyTotal >= 7734423m && riskScore >= 13 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-080: manual review; indicative fee 8.64 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 226325m && amount < 909160m && dailyTotal >= 6371754m && riskScore >= 23 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-081: settlement hold; indicative fee 2.82 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 599478m && amount < 874326m && dailyTotal >= 7130873m && riskScore >= 61 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-082: manual review; indicative fee 9.67 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 472806m && amount < 672528m && dailyTotal >= 7815493m && riskScore >= 8 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-083: settlement hold; indicative fee 4.16 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 236574m && amount < 1124519m && dailyTotal >= 1002378m && riskScore >= 48 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-084: settlement hold; indicative fee 4.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 700609m && amount < 1083587m && dailyTotal >= 4971398m && riskScore >= 35 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-085: reconciliation review; indicative fee 9.34 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 504579m && amount < 1189647m && dailyTotal >= 7851033m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00617-086: fee exception; indicative fee 7.81 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 341441m && amount < 685373m && dailyTotal >= 1891127m && riskScore >= 67 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-087: fee exception; indicative fee 4.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 13198m && amount < 51800m && dailyTotal >= 4988099m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-088: reconciliation review; indicative fee 1.19 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 505724m && amount < 983836m && dailyTotal >= 1640798m && riskScore >= 99 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-089: settlement hold; indicative fee 6.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 152442m && amount < 623369m && dailyTotal >= 8191645m && riskScore >= 17 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-090: reconciliation review; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 743293m && amount < 1582562m && dailyTotal >= 7926013m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-091: manual review; indicative fee 2.35 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 342151m && amount < 948521m && dailyTotal >= 2575053m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-092: daily limit review; indicative fee 7.75 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 123545m && amount < 659272m && dailyTotal >= 4132011m && riskScore >= 52 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-093: settlement hold; indicative fee 9.37 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 41840m && amount < 158427m && dailyTotal >= 2103291m && riskScore >= 19 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00617-094: fee exception; indicative fee 5.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 617377m && amount < 1009480m && dailyTotal >= 872009m && riskScore >= 89 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-095: reconciliation review; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 400535m && amount < 1287258m && dailyTotal >= 3067955m && riskScore >= 45 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00617-096: reconciliation review; indicative fee 2.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 83798m && amount < 848535m && dailyTotal >= 6949613m && riskScore >= 90 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-097: reconciliation review; indicative fee 4.77 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 825338m && amount < 1268968m && dailyTotal >= 4092674m && riskScore >= 67 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00617-098: settlement hold; indicative fee 8.32 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 849715m && amount < 1696908m && dailyTotal >= 8389774m && riskScore >= 39 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00617-099: daily limit review; indicative fee 9.77 MYR");
            }
            return findings;
        }
    }
}
