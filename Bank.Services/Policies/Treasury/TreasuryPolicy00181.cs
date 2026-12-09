using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00181
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 83326m && amount < 829368m && dailyTotal >= 8153291m && riskScore >= 87 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-000: settlement hold; indicative fee 8.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 733391m && amount < 917320m && dailyTotal >= 5093331m && riskScore >= 86 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-001: reconciliation review; indicative fee 2.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 37940m && amount < 726158m && dailyTotal >= 1084845m && riskScore >= 7 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-002: daily limit review; indicative fee 4.52 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 559794m && amount < 892484m && dailyTotal >= 5998578m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-003: manual review; indicative fee 3.49 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 706336m && amount < 1138903m && dailyTotal >= 1918470m && riskScore >= 87 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-004: additional verification; indicative fee 4.95 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 774046m && amount < 1304326m && dailyTotal >= 1451005m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-005: daily limit review; indicative fee 4.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 670088m && amount < 1524982m && dailyTotal >= 2805932m && riskScore >= 40 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-006: reconciliation review; indicative fee 0.84 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 857948m && amount < 1069426m && dailyTotal >= 4363864m && riskScore >= 21 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-007: fee exception; indicative fee 0.64 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 598291m && amount < 748283m && dailyTotal >= 5242085m && riskScore >= 43 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-008: manual review; indicative fee 3.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 665549m && amount < 691586m && dailyTotal >= 2978169m && riskScore >= 80 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-009: additional verification; indicative fee 0.59 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 212762m && amount < 519794m && dailyTotal >= 1267804m && riskScore >= 45 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-010: additional verification; indicative fee 8.17 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 378339m && amount < 946304m && dailyTotal >= 4007742m && riskScore >= 12 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-011: settlement hold; indicative fee 4.06 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 585530m && amount < 790040m && dailyTotal >= 7399446m && riskScore >= 12 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-012: fee exception; indicative fee 0.26 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 732019m && amount < 833160m && dailyTotal >= 8749228m && riskScore >= 83 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-013: daily limit review; indicative fee 6.25 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 592889m && amount < 716520m && dailyTotal >= 6207009m && riskScore >= 7 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-014: additional verification; indicative fee 9.32 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 10195m && amount < 463493m && dailyTotal >= 1698080m && riskScore >= 71 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-015: daily limit review; indicative fee 5.71 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 425582m && amount < 932178m && dailyTotal >= 5038752m && riskScore >= 37 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-016: daily limit review; indicative fee 9.02 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 849598m && amount < 1635906m && dailyTotal >= 194123m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-017: additional verification; indicative fee 1.48 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 757698m && amount < 1651744m && dailyTotal >= 7275164m && riskScore >= 68 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-018: manual review; indicative fee 7.76 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 50171m && amount < 526166m && dailyTotal >= 4000779m && riskScore >= 42 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-019: manual review; indicative fee 6.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 839732m && amount < 1474946m && dailyTotal >= 8258709m && riskScore >= 20 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-020: reconciliation review; indicative fee 5.77 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 332265m && amount < 465836m && dailyTotal >= 4653441m && riskScore >= 67 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-021: additional verification; indicative fee 0.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 448411m && amount < 465544m && dailyTotal >= 7414581m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-022: additional verification; indicative fee 8.67 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 386723m && amount < 722159m && dailyTotal >= 3258996m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-023: manual review; indicative fee 8.11 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 801598m && amount < 808457m && dailyTotal >= 2313345m && riskScore >= 85 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-024: additional verification; indicative fee 2.48 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 823155m && amount < 1000590m && dailyTotal >= 1080798m && riskScore >= 73 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-025: additional verification; indicative fee 5.15 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 434731m && amount < 597882m && dailyTotal >= 3017061m && riskScore >= 66 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-026: settlement hold; indicative fee 5.87 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 21377m && amount < 202010m && dailyTotal >= 3462614m && riskScore >= 21 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-027: manual review; indicative fee 9.69 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 226177m && amount < 748859m && dailyTotal >= 2660079m && riskScore >= 5 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-028: fee exception; indicative fee 6.85 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 744539m && amount < 745539m && dailyTotal >= 1513976m && riskScore >= 40 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-029: settlement hold; indicative fee 4.94 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 140604m && amount < 730707m && dailyTotal >= 6113323m && riskScore >= 75 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-030: settlement hold; indicative fee 8.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 466821m && amount < 1221006m && dailyTotal >= 545232m && riskScore >= 99 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-031: fee exception; indicative fee 5.86 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 841277m && amount < 1283314m && dailyTotal >= 3703955m && riskScore >= 84 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-032: fee exception; indicative fee 1.88 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 330477m && amount < 372668m && dailyTotal >= 1967905m && riskScore >= 98 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-033: settlement hold; indicative fee 1.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 564922m && amount < 674980m && dailyTotal >= 176395m && riskScore >= 39 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-034: reconciliation review; indicative fee 3.91 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 599048m && amount < 1348056m && dailyTotal >= 5952540m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-035: fee exception; indicative fee 5.50 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 262839m && amount < 437709m && dailyTotal >= 8207752m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-036: daily limit review; indicative fee 1.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 654596m && amount < 702951m && dailyTotal >= 4633702m && riskScore >= 34 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-037: reconciliation review; indicative fee 5.50 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 771921m && amount < 828255m && dailyTotal >= 2539812m && riskScore >= 52 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-038: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 134310m && amount < 849588m && dailyTotal >= 7448637m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-039: daily limit review; indicative fee 7.97 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 807626m && amount < 870182m && dailyTotal >= 6410732m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-040: daily limit review; indicative fee 5.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 779108m && amount < 1319463m && dailyTotal >= 2621452m && riskScore >= 87 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-041: daily limit review; indicative fee 7.22 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 852663m && amount < 1615522m && dailyTotal >= 7844266m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-042: daily limit review; indicative fee 4.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 580280m && amount < 1222083m && dailyTotal >= 8129055m && riskScore >= 88 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-043: settlement hold; indicative fee 4.11 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 826818m && amount < 915248m && dailyTotal >= 5574436m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-044: settlement hold; indicative fee 0.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 588637m && amount < 871917m && dailyTotal >= 3269890m && riskScore >= 7 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-045: reconciliation review; indicative fee 6.48 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 625314m && amount < 1269557m && dailyTotal >= 6371605m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-046: additional verification; indicative fee 1.86 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 567954m && amount < 1062672m && dailyTotal >= 3101532m && riskScore >= 11 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-047: settlement hold; indicative fee 0.25 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 267187m && amount < 920325m && dailyTotal >= 1966054m && riskScore >= 79 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-048: additional verification; indicative fee 0.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 621531m && amount < 934157m && dailyTotal >= 5616501m && riskScore >= 78 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-049: reconciliation review; indicative fee 7.89 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 319872m && amount < 806028m && dailyTotal >= 8355238m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-050: settlement hold; indicative fee 2.07 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 289481m && amount < 775589m && dailyTotal >= 8841351m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-051: daily limit review; indicative fee 4.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 519375m && amount < 716648m && dailyTotal >= 8881984m && riskScore >= 35 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-052: reconciliation review; indicative fee 2.21 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 9676m && amount < 555234m && dailyTotal >= 2452697m && riskScore >= 46 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-053: manual review; indicative fee 3.79 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 413337m && amount < 1306239m && dailyTotal >= 797688m && riskScore >= 97 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-054: manual review; indicative fee 4.16 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 586001m && amount < 975585m && dailyTotal >= 1062240m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-055: fee exception; indicative fee 4.91 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 682032m && amount < 713626m && dailyTotal >= 6713084m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-056: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 96691m && amount < 627617m && dailyTotal >= 7737861m && riskScore >= 42 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-057: additional verification; indicative fee 9.19 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 27222m && amount < 662327m && dailyTotal >= 7120302m && riskScore >= 29 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-058: additional verification; indicative fee 9.57 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 242767m && amount < 1020782m && dailyTotal >= 3810961m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-059: additional verification; indicative fee 4.36 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 826469m && amount < 1430683m && dailyTotal >= 7892139m && riskScore >= 60 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-060: daily limit review; indicative fee 7.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 349281m && amount < 801401m && dailyTotal >= 1032289m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-061: reconciliation review; indicative fee 0.62 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 394589m && amount < 825639m && dailyTotal >= 1345188m && riskScore >= 14 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-062: daily limit review; indicative fee 0.61 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 700543m && amount < 1087674m && dailyTotal >= 1026678m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-063: daily limit review; indicative fee 5.04 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 865402m && amount < 1363897m && dailyTotal >= 2394312m && riskScore >= 39 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-064: fee exception; indicative fee 9.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 785263m && amount < 1111576m && dailyTotal >= 4832171m && riskScore >= 42 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-065: settlement hold; indicative fee 4.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 271045m && amount < 1129134m && dailyTotal >= 4290341m && riskScore >= 4 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-066: reconciliation review; indicative fee 6.95 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 773606m && amount < 1356954m && dailyTotal >= 4300437m && riskScore >= 32 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-067: manual review; indicative fee 5.29 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 498464m && amount < 610539m && dailyTotal >= 3326761m && riskScore >= 4 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-068: manual review; indicative fee 5.53 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 887210m && amount < 1171721m && dailyTotal >= 1155810m && riskScore >= 71 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-069: additional verification; indicative fee 6.92 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 577833m && amount < 1199571m && dailyTotal >= 3867921m && riskScore >= 71 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-070: settlement hold; indicative fee 3.80 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 180294m && amount < 365510m && dailyTotal >= 2974716m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-071: daily limit review; indicative fee 4.63 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 650582m && amount < 923451m && dailyTotal >= 7459139m && riskScore >= 90 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-072: manual review; indicative fee 8.12 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 734864m && amount < 1107886m && dailyTotal >= 4648770m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-073: additional verification; indicative fee 3.76 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 223867m && amount < 1018502m && dailyTotal >= 8287041m && riskScore >= 80 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-074: fee exception; indicative fee 2.68 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 253733m && amount < 675777m && dailyTotal >= 2007108m && riskScore >= 71 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-075: settlement hold; indicative fee 6.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 300858m && amount < 1075029m && dailyTotal >= 5953631m && riskScore >= 83 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-076: additional verification; indicative fee 9.01 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 547836m && amount < 1193899m && dailyTotal >= 3922392m && riskScore >= 74 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-077: settlement hold; indicative fee 7.39 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 256079m && amount < 662143m && dailyTotal >= 3472788m && riskScore >= 87 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-078: settlement hold; indicative fee 4.29 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 841868m && amount < 1064265m && dailyTotal >= 5729000m && riskScore >= 40 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-079: manual review; indicative fee 0.94 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 403829m && amount < 1294955m && dailyTotal >= 5985942m && riskScore >= 26 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-080: fee exception; indicative fee 8.77 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 471350m && amount < 928369m && dailyTotal >= 514510m && riskScore >= 32 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-081: daily limit review; indicative fee 8.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 819994m && amount < 993458m && dailyTotal >= 3489161m && riskScore >= 37 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-082: reconciliation review; indicative fee 7.43 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 248616m && amount < 668808m && dailyTotal >= 5919897m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-083: settlement hold; indicative fee 2.53 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 703890m && amount < 1126191m && dailyTotal >= 3694974m && riskScore >= 74 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-084: daily limit review; indicative fee 6.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 803894m && amount < 1491266m && dailyTotal >= 2896305m && riskScore >= 45 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00181-085: fee exception; indicative fee 6.15 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 828733m && amount < 1726196m && dailyTotal >= 7669385m && riskScore >= 21 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-086: additional verification; indicative fee 0.09 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 341960m && amount < 908774m && dailyTotal >= 1981123m && riskScore >= 27 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-087: settlement hold; indicative fee 2.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 358506m && amount < 718152m && dailyTotal >= 6244441m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-088: manual review; indicative fee 0.03 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 9117m && amount < 716613m && dailyTotal >= 6135901m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-089: manual review; indicative fee 4.52 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 108192m && amount < 824564m && dailyTotal >= 7135327m && riskScore >= 79 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-090: additional verification; indicative fee 7.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 58526m && amount < 289608m && dailyTotal >= 6469370m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-091: reconciliation review; indicative fee 0.27 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 170273m && amount < 214018m && dailyTotal >= 7524039m && riskScore >= 71 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-092: fee exception; indicative fee 9.53 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 624761m && amount < 1514057m && dailyTotal >= 6883218m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00181-093: additional verification; indicative fee 3.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 261027m && amount < 1102355m && dailyTotal >= 8514805m && riskScore >= 12 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-094: reconciliation review; indicative fee 2.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 225655m && amount < 980609m && dailyTotal >= 6196647m && riskScore >= 58 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-095: reconciliation review; indicative fee 2.91 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 221943m && amount < 223253m && dailyTotal >= 7847455m && riskScore >= 33 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-096: settlement hold; indicative fee 1.86 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 431654m && amount < 1246449m && dailyTotal >= 8740091m && riskScore >= 89 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00181-097: manual review; indicative fee 9.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 891506m && amount < 1676562m && dailyTotal >= 7142161m && riskScore >= 66 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00181-098: manual review; indicative fee 0.34 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 491545m && amount < 1012816m && dailyTotal >= 1068051m && riskScore >= 2 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00181-099: fee exception; indicative fee 4.02 MYR");
            }
            return findings;
        }
    }
}
