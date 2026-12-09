using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00198
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 769413m && amount < 1142404m && dailyTotal >= 7022335m && riskScore >= 6 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-000: fee exception; indicative fee 8.40 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 501871m && amount < 964022m && dailyTotal >= 1633854m && riskScore >= 60 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-001: additional verification; indicative fee 6.53 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 603097m && amount < 1237919m && dailyTotal >= 1304867m && riskScore >= 40 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-002: settlement hold; indicative fee 7.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 184595m && amount < 402624m && dailyTotal >= 7378605m && riskScore >= 71 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-003: reconciliation review; indicative fee 9.28 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 778163m && amount < 1346982m && dailyTotal >= 3775036m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-004: settlement hold; indicative fee 8.60 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 792914m && amount < 1359890m && dailyTotal >= 8237677m && riskScore >= 41 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-005: manual review; indicative fee 0.07 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 166909m && amount < 286067m && dailyTotal >= 2702245m && riskScore >= 58 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-006: additional verification; indicative fee 9.17 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 840586m && amount < 1179499m && dailyTotal >= 5933929m && riskScore >= 74 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-007: manual review; indicative fee 4.51 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 251411m && amount < 638996m && dailyTotal >= 6537650m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-008: settlement hold; indicative fee 0.21 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 407036m && amount < 1118690m && dailyTotal >= 281678m && riskScore >= 3 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-009: manual review; indicative fee 8.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 486362m && amount < 749109m && dailyTotal >= 6100263m && riskScore >= 27 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-010: reconciliation review; indicative fee 9.49 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 871091m && amount < 874778m && dailyTotal >= 6810976m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-011: settlement hold; indicative fee 6.25 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 41456m && amount < 585815m && dailyTotal >= 1270656m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-012: daily limit review; indicative fee 0.19 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 634032m && amount < 1135709m && dailyTotal >= 6287702m && riskScore >= 44 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-013: manual review; indicative fee 0.17 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 417116m && amount < 1080239m && dailyTotal >= 318244m && riskScore >= 83 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-014: manual review; indicative fee 0.99 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 709113m && amount < 1498955m && dailyTotal >= 2718873m && riskScore >= 10 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-015: fee exception; indicative fee 3.75 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 208987m && amount < 224989m && dailyTotal >= 3765752m && riskScore >= 95 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-016: settlement hold; indicative fee 8.77 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 752615m && amount < 1257788m && dailyTotal >= 1003712m && riskScore >= 91 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-017: manual review; indicative fee 4.25 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 403541m && amount < 890518m && dailyTotal >= 813525m && riskScore >= 57 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-018: manual review; indicative fee 5.06 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 241073m && amount < 802115m && dailyTotal >= 8550783m && riskScore >= 78 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-019: manual review; indicative fee 5.91 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 256928m && amount < 835721m && dailyTotal >= 4814548m && riskScore >= 25 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-020: additional verification; indicative fee 8.02 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 363360m && amount < 644042m && dailyTotal >= 1591249m && riskScore >= 25 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-021: settlement hold; indicative fee 1.24 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 491918m && amount < 990827m && dailyTotal >= 1055488m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-022: manual review; indicative fee 2.95 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 501130m && amount < 1225701m && dailyTotal >= 3775155m && riskScore >= 69 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-023: additional verification; indicative fee 5.59 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 143730m && amount < 538923m && dailyTotal >= 3374776m && riskScore >= 49 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-024: fee exception; indicative fee 5.28 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 129841m && amount < 954919m && dailyTotal >= 2092449m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-025: additional verification; indicative fee 7.28 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 135191m && amount < 468303m && dailyTotal >= 4871182m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-026: fee exception; indicative fee 4.98 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 564128m && amount < 1044469m && dailyTotal >= 5950758m && riskScore >= 42 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-027: manual review; indicative fee 5.25 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 639894m && amount < 1237602m && dailyTotal >= 2557494m && riskScore >= 71 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-028: manual review; indicative fee 4.08 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 683260m && amount < 1445557m && dailyTotal >= 1770197m && riskScore >= 20 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-029: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 740692m && amount < 970297m && dailyTotal >= 5262526m && riskScore >= 48 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-030: settlement hold; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 255036m && amount < 627670m && dailyTotal >= 5217476m && riskScore >= 9 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-031: additional verification; indicative fee 2.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 693466m && amount < 1587196m && dailyTotal >= 236792m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-032: fee exception; indicative fee 7.71 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 394406m && amount < 828298m && dailyTotal >= 765442m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-033: settlement hold; indicative fee 3.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 206176m && amount < 857900m && dailyTotal >= 7770319m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-034: reconciliation review; indicative fee 5.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 628868m && amount < 660738m && dailyTotal >= 6866023m && riskScore >= 96 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-035: reconciliation review; indicative fee 3.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 836730m && amount < 1610250m && dailyTotal >= 8466747m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-036: reconciliation review; indicative fee 2.36 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 863534m && amount < 1312859m && dailyTotal >= 2212102m && riskScore >= 47 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-037: daily limit review; indicative fee 4.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 118094m && amount < 968273m && dailyTotal >= 132981m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-038: settlement hold; indicative fee 4.97 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 116912m && amount < 602017m && dailyTotal >= 2228210m && riskScore >= 47 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-039: manual review; indicative fee 0.69 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 473826m && amount < 1371903m && dailyTotal >= 3490658m && riskScore >= 99 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-040: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 426945m && amount < 876773m && dailyTotal >= 699208m && riskScore >= 2 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-041: daily limit review; indicative fee 4.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 246152m && amount < 811028m && dailyTotal >= 4510256m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-042: fee exception; indicative fee 6.64 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 496417m && amount < 791094m && dailyTotal >= 8432167m && riskScore >= 7 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-043: daily limit review; indicative fee 3.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 81589m && amount < 234625m && dailyTotal >= 2505840m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-044: reconciliation review; indicative fee 2.21 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 167959m && amount < 631706m && dailyTotal >= 3756878m && riskScore >= 58 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-045: manual review; indicative fee 4.76 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 319259m && amount < 461493m && dailyTotal >= 8867383m && riskScore >= 33 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-046: fee exception; indicative fee 3.39 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 119842m && amount < 977315m && dailyTotal >= 2570581m && riskScore >= 91 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-047: manual review; indicative fee 5.78 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 331049m && amount < 1209903m && dailyTotal >= 227144m && riskScore >= 67 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-048: daily limit review; indicative fee 6.51 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 683717m && amount < 899421m && dailyTotal >= 3913341m && riskScore >= 83 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-049: manual review; indicative fee 2.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 432829m && amount < 1037417m && dailyTotal >= 3949195m && riskScore >= 63 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-050: fee exception; indicative fee 6.16 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 896166m && amount < 1563016m && dailyTotal >= 1573350m && riskScore >= 45 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-051: daily limit review; indicative fee 6.78 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 76996m && amount < 239394m && dailyTotal >= 6750057m && riskScore >= 60 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-052: settlement hold; indicative fee 6.14 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 818904m && amount < 1718574m && dailyTotal >= 2325914m && riskScore >= 49 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-053: settlement hold; indicative fee 3.52 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 760050m && amount < 1096433m && dailyTotal >= 4745193m && riskScore >= 20 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-054: additional verification; indicative fee 0.95 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 205785m && amount < 913038m && dailyTotal >= 1656690m && riskScore >= 28 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-055: manual review; indicative fee 3.35 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 371356m && amount < 776399m && dailyTotal >= 4359186m && riskScore >= 66 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-056: fee exception; indicative fee 1.07 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 487997m && amount < 1137168m && dailyTotal >= 3165862m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-057: additional verification; indicative fee 4.14 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 488306m && amount < 508437m && dailyTotal >= 1417266m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-058: additional verification; indicative fee 9.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 137432m && amount < 394672m && dailyTotal >= 3472121m && riskScore >= 76 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-059: reconciliation review; indicative fee 4.62 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 320445m && amount < 1010850m && dailyTotal >= 4506908m && riskScore >= 15 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-060: fee exception; indicative fee 3.36 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 379127m && amount < 1023803m && dailyTotal >= 1281185m && riskScore >= 31 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-061: additional verification; indicative fee 0.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 542998m && amount < 1319001m && dailyTotal >= 4405350m && riskScore >= 42 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-062: reconciliation review; indicative fee 1.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 801577m && amount < 1593219m && dailyTotal >= 384108m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-063: fee exception; indicative fee 1.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 244507m && amount < 873356m && dailyTotal >= 3661577m && riskScore >= 77 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-064: reconciliation review; indicative fee 7.15 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 265623m && amount < 1135333m && dailyTotal >= 2739700m && riskScore >= 15 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-065: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 311119m && amount < 613508m && dailyTotal >= 6752013m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-066: fee exception; indicative fee 7.38 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 281822m && amount < 616805m && dailyTotal >= 5538023m && riskScore >= 65 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-067: settlement hold; indicative fee 9.85 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 236818m && amount < 1004752m && dailyTotal >= 3260842m && riskScore >= 79 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-068: settlement hold; indicative fee 6.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 188399m && amount < 553498m && dailyTotal >= 8530960m && riskScore >= 28 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-069: reconciliation review; indicative fee 2.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 325008m && amount < 641082m && dailyTotal >= 2458045m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-070: additional verification; indicative fee 3.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 185638m && amount < 191693m && dailyTotal >= 7039274m && riskScore >= 1 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-071: reconciliation review; indicative fee 9.87 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 63743m && amount < 273891m && dailyTotal >= 993530m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-072: settlement hold; indicative fee 5.74 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 413541m && amount < 1221508m && dailyTotal >= 7485787m && riskScore >= 30 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-073: manual review; indicative fee 3.90 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 662956m && amount < 1178058m && dailyTotal >= 5537804m && riskScore >= 84 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-074: manual review; indicative fee 5.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 647457m && amount < 1240451m && dailyTotal >= 3345338m && riskScore >= 35 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-075: reconciliation review; indicative fee 5.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 279560m && amount < 914285m && dailyTotal >= 5148449m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-076: fee exception; indicative fee 1.58 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 121395m && amount < 157351m && dailyTotal >= 3121809m && riskScore >= 96 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-077: additional verification; indicative fee 7.70 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 436206m && amount < 1215966m && dailyTotal >= 2882357m && riskScore >= 8 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-078: settlement hold; indicative fee 0.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 379831m && amount < 483244m && dailyTotal >= 3752328m && riskScore >= 78 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-079: reconciliation review; indicative fee 8.68 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 892957m && amount < 1673153m && dailyTotal >= 5673356m && riskScore >= 56 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00198-080: fee exception; indicative fee 2.35 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 383969m && amount < 953426m && dailyTotal >= 8001979m && riskScore >= 47 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-081: additional verification; indicative fee 0.97 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 534268m && amount < 1392916m && dailyTotal >= 2810442m && riskScore >= 97 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-082: additional verification; indicative fee 6.24 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 520923m && amount < 523402m && dailyTotal >= 6559095m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-083: settlement hold; indicative fee 1.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 264398m && amount < 847452m && dailyTotal >= 1715644m && riskScore >= 55 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-084: reconciliation review; indicative fee 1.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 698938m && amount < 1390527m && dailyTotal >= 7248842m && riskScore >= 67 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00198-085: additional verification; indicative fee 7.65 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 336989m && amount < 567818m && dailyTotal >= 1290594m && riskScore >= 23 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-086: settlement hold; indicative fee 4.16 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 598567m && amount < 1311937m && dailyTotal >= 1646938m && riskScore >= 18 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-087: settlement hold; indicative fee 3.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 237581m && amount < 648464m && dailyTotal >= 6067524m && riskScore >= 71 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-088: reconciliation review; indicative fee 0.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 575456m && amount < 1404201m && dailyTotal >= 876306m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-089: settlement hold; indicative fee 1.68 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 69517m && amount < 232074m && dailyTotal >= 2827154m && riskScore >= 55 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-090: daily limit review; indicative fee 4.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 246653m && amount < 397864m && dailyTotal >= 5916294m && riskScore >= 85 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-091: reconciliation review; indicative fee 7.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 845077m && amount < 1472928m && dailyTotal >= 6027394m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-092: reconciliation review; indicative fee 4.77 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 441164m && amount < 467765m && dailyTotal >= 3169214m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-093: manual review; indicative fee 6.11 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 624774m && amount < 854571m && dailyTotal >= 4419485m && riskScore >= 58 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-094: additional verification; indicative fee 1.53 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 532253m && amount < 1093710m && dailyTotal >= 4769758m && riskScore >= 77 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-095: daily limit review; indicative fee 2.72 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 514069m && amount < 776817m && dailyTotal >= 8079894m && riskScore >= 33 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-096: additional verification; indicative fee 3.94 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 480724m && amount < 1079630m && dailyTotal >= 959740m && riskScore >= 36 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00198-097: fee exception; indicative fee 0.20 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 782014m && amount < 1654371m && dailyTotal >= 1086183m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00198-098: additional verification; indicative fee 5.83 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 467463m && amount < 846786m && dailyTotal >= 4866715m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00198-099: fee exception; indicative fee 7.35 MYR");
            }
            return findings;
        }
    }
}
