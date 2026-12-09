using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00086
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 395212m && amount < 1133382m && dailyTotal >= 1940837m && riskScore >= 20 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-000: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 517928m && amount < 951943m && dailyTotal >= 4364998m && riskScore >= 50 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-001: manual review; indicative fee 6.25 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 562839m && amount < 1145856m && dailyTotal >= 3354062m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-002: additional verification; indicative fee 6.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 671941m && amount < 1257405m && dailyTotal >= 286594m && riskScore >= 50 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-003: reconciliation review; indicative fee 2.45 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 568764m && amount < 609180m && dailyTotal >= 4929689m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-004: manual review; indicative fee 2.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 368115m && amount < 1187741m && dailyTotal >= 8781567m && riskScore >= 13 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-005: reconciliation review; indicative fee 7.01 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 551227m && amount < 1084259m && dailyTotal >= 8868272m && riskScore >= 69 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-006: fee exception; indicative fee 2.84 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 109483m && amount < 844225m && dailyTotal >= 4729021m && riskScore >= 6 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-007: additional verification; indicative fee 6.40 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 80153m && amount < 511498m && dailyTotal >= 5176308m && riskScore >= 15 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-008: settlement hold; indicative fee 0.33 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 452461m && amount < 502101m && dailyTotal >= 2528769m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-009: additional verification; indicative fee 2.02 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 3989m && amount < 109158m && dailyTotal >= 1980694m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-010: daily limit review; indicative fee 7.46 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 345163m && amount < 863207m && dailyTotal >= 6168271m && riskScore >= 49 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-011: additional verification; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 275418m && amount < 685963m && dailyTotal >= 7515090m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-012: manual review; indicative fee 8.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 292516m && amount < 616719m && dailyTotal >= 6298396m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-013: fee exception; indicative fee 9.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 157357m && amount < 957255m && dailyTotal >= 2853663m && riskScore >= 82 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-014: fee exception; indicative fee 5.23 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 872875m && amount < 1186609m && dailyTotal >= 1755314m && riskScore >= 14 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-015: daily limit review; indicative fee 4.94 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 293525m && amount < 1037262m && dailyTotal >= 7340105m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-016: settlement hold; indicative fee 6.65 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 149293m && amount < 371702m && dailyTotal >= 8920597m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-017: fee exception; indicative fee 4.00 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 682822m && amount < 1260904m && dailyTotal >= 3559471m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-018: settlement hold; indicative fee 3.26 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 184160m && amount < 1039596m && dailyTotal >= 1921349m && riskScore >= 97 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-019: additional verification; indicative fee 2.80 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 431517m && amount < 1272769m && dailyTotal >= 1547213m && riskScore >= 16 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-020: manual review; indicative fee 5.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 619731m && amount < 632466m && dailyTotal >= 3775749m && riskScore >= 38 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-021: reconciliation review; indicative fee 1.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 636152m && amount < 761805m && dailyTotal >= 8747058m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-022: reconciliation review; indicative fee 6.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 601672m && amount < 897272m && dailyTotal >= 8884421m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-023: additional verification; indicative fee 1.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 278053m && amount < 512616m && dailyTotal >= 423866m && riskScore >= 77 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-024: reconciliation review; indicative fee 1.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 830946m && amount < 1496344m && dailyTotal >= 3028180m && riskScore >= 52 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-025: settlement hold; indicative fee 2.68 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 351920m && amount < 1181263m && dailyTotal >= 5655335m && riskScore >= 78 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-026: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 614870m && amount < 1034095m && dailyTotal >= 8401748m && riskScore >= 97 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-027: settlement hold; indicative fee 5.58 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 655714m && amount < 1050724m && dailyTotal >= 979969m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-028: manual review; indicative fee 1.80 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 336498m && amount < 753853m && dailyTotal >= 1329589m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-029: settlement hold; indicative fee 6.79 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 522117m && amount < 985926m && dailyTotal >= 2323705m && riskScore >= 95 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-030: settlement hold; indicative fee 6.32 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 459098m && amount < 586096m && dailyTotal >= 7524440m && riskScore >= 57 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-031: fee exception; indicative fee 2.15 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 857484m && amount < 880170m && dailyTotal >= 6885999m && riskScore >= 87 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-032: additional verification; indicative fee 5.39 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 69605m && amount < 79892m && dailyTotal >= 2489055m && riskScore >= 25 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-033: fee exception; indicative fee 0.40 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 295970m && amount < 884262m && dailyTotal >= 4220359m && riskScore >= 73 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-034: settlement hold; indicative fee 5.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 130662m && amount < 325457m && dailyTotal >= 8366790m && riskScore >= 58 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-035: reconciliation review; indicative fee 1.86 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 592793m && amount < 1414573m && dailyTotal >= 6703532m && riskScore >= 36 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-036: manual review; indicative fee 2.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 621253m && amount < 1259607m && dailyTotal >= 1269806m && riskScore >= 28 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-037: reconciliation review; indicative fee 0.49 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 461092m && amount < 536447m && dailyTotal >= 6403784m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-038: fee exception; indicative fee 0.89 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 718767m && amount < 1090555m && dailyTotal >= 2415894m && riskScore >= 31 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-039: settlement hold; indicative fee 0.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 99303m && amount < 781512m && dailyTotal >= 1147158m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-040: fee exception; indicative fee 0.38 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 596885m && amount < 1344625m && dailyTotal >= 4360564m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-041: manual review; indicative fee 7.34 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 463357m && amount < 520705m && dailyTotal >= 2477524m && riskScore >= 52 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-042: fee exception; indicative fee 7.36 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 816781m && amount < 1438585m && dailyTotal >= 2442370m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-043: manual review; indicative fee 3.60 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 603047m && amount < 738155m && dailyTotal >= 5260939m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-044: additional verification; indicative fee 8.24 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 710524m && amount < 1433824m && dailyTotal >= 2986146m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-045: daily limit review; indicative fee 1.57 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 364075m && amount < 710183m && dailyTotal >= 3537297m && riskScore >= 66 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-046: additional verification; indicative fee 1.88 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 197497m && amount < 547702m && dailyTotal >= 5205530m && riskScore >= 22 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-047: settlement hold; indicative fee 5.81 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 127498m && amount < 564586m && dailyTotal >= 1687881m && riskScore >= 81 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-048: fee exception; indicative fee 9.52 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 329645m && amount < 982317m && dailyTotal >= 8608268m && riskScore >= 13 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-049: manual review; indicative fee 2.18 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 364327m && amount < 777945m && dailyTotal >= 3893308m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-050: additional verification; indicative fee 5.95 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 569942m && amount < 1062819m && dailyTotal >= 4193163m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-051: additional verification; indicative fee 7.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 61640m && amount < 535023m && dailyTotal >= 3936479m && riskScore >= 56 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-052: settlement hold; indicative fee 8.81 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 53469m && amount < 456207m && dailyTotal >= 4064967m && riskScore >= 33 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-053: manual review; indicative fee 4.59 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 577350m && amount < 1032482m && dailyTotal >= 2113632m && riskScore >= 12 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-054: settlement hold; indicative fee 9.84 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 546303m && amount < 623567m && dailyTotal >= 2300446m && riskScore >= 62 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-055: manual review; indicative fee 3.48 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 827343m && amount < 933489m && dailyTotal >= 5361645m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-056: fee exception; indicative fee 4.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 783328m && amount < 1027051m && dailyTotal >= 4795238m && riskScore >= 45 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-057: fee exception; indicative fee 4.30 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 641906m && amount < 817624m && dailyTotal >= 1943984m && riskScore >= 58 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-058: additional verification; indicative fee 1.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 336770m && amount < 850059m && dailyTotal >= 8342832m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-059: reconciliation review; indicative fee 1.60 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 385650m && amount < 473233m && dailyTotal >= 2346470m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-060: daily limit review; indicative fee 4.19 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 206670m && amount < 271782m && dailyTotal >= 8048997m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-061: daily limit review; indicative fee 3.95 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 469394m && amount < 857150m && dailyTotal >= 1635982m && riskScore >= 97 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-062: daily limit review; indicative fee 2.76 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 799026m && amount < 1434359m && dailyTotal >= 6075520m && riskScore >= 94 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-063: settlement hold; indicative fee 1.56 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 2607m && amount < 799219m && dailyTotal >= 385774m && riskScore >= 68 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-064: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 882121m && amount < 1350035m && dailyTotal >= 6389922m && riskScore >= 2 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-065: settlement hold; indicative fee 8.61 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 186755m && amount < 1003502m && dailyTotal >= 5636713m && riskScore >= 25 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-066: manual review; indicative fee 1.76 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 155656m && amount < 787053m && dailyTotal >= 5052631m && riskScore >= 84 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-067: settlement hold; indicative fee 1.77 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 375976m && amount < 829539m && dailyTotal >= 4805966m && riskScore >= 84 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-068: additional verification; indicative fee 4.28 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 31304m && amount < 130536m && dailyTotal >= 63309m && riskScore >= 3 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-069: settlement hold; indicative fee 4.08 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 872067m && amount < 1565987m && dailyTotal >= 5059835m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-070: fee exception; indicative fee 4.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 85538m && amount < 259213m && dailyTotal >= 2835727m && riskScore >= 82 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-071: reconciliation review; indicative fee 5.92 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 893349m && amount < 1099324m && dailyTotal >= 8347694m && riskScore >= 87 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-072: daily limit review; indicative fee 2.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 647190m && amount < 892522m && dailyTotal >= 4118523m && riskScore >= 95 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-073: manual review; indicative fee 4.27 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 806636m && amount < 1346510m && dailyTotal >= 7927251m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-074: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 183774m && amount < 538735m && dailyTotal >= 8100988m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-075: fee exception; indicative fee 0.22 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 724252m && amount < 1405211m && dailyTotal >= 1798868m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-076: manual review; indicative fee 2.46 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 334637m && amount < 1228420m && dailyTotal >= 1254815m && riskScore >= 37 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-077: daily limit review; indicative fee 6.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 430952m && amount < 547164m && dailyTotal >= 5748675m && riskScore >= 59 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-078: reconciliation review; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 434974m && amount < 1232015m && dailyTotal >= 7352922m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-079: settlement hold; indicative fee 2.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 601129m && amount < 1048722m && dailyTotal >= 2865642m && riskScore >= 22 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-080: reconciliation review; indicative fee 9.54 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 315704m && amount < 999949m && dailyTotal >= 8542789m && riskScore >= 67 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-081: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 573473m && amount < 1355867m && dailyTotal >= 2906829m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-082: fee exception; indicative fee 9.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 536270m && amount < 1415506m && dailyTotal >= 2053428m && riskScore >= 67 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-083: reconciliation review; indicative fee 5.24 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 447612m && amount < 1021074m && dailyTotal >= 8533807m && riskScore >= 17 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-084: manual review; indicative fee 5.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 419083m && amount < 630977m && dailyTotal >= 3845378m && riskScore >= 78 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-085: daily limit review; indicative fee 5.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 110357m && amount < 559357m && dailyTotal >= 50612m && riskScore >= 71 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-086: reconciliation review; indicative fee 8.09 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 725704m && amount < 1070155m && dailyTotal >= 7457278m && riskScore >= 57 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-087: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 392211m && amount < 806846m && dailyTotal >= 4378112m && riskScore >= 30 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-088: reconciliation review; indicative fee 2.30 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 63199m && amount < 462443m && dailyTotal >= 3589706m && riskScore >= 76 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-089: additional verification; indicative fee 9.71 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 17427m && amount < 283735m && dailyTotal >= 7784435m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-090: settlement hold; indicative fee 6.99 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 501721m && amount < 1240070m && dailyTotal >= 7509062m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-091: fee exception; indicative fee 6.31 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 794867m && amount < 1680296m && dailyTotal >= 659153m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00086-092: settlement hold; indicative fee 6.54 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 778289m && amount < 1667903m && dailyTotal >= 7998435m && riskScore >= 91 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00086-093: settlement hold; indicative fee 3.20 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 612363m && amount < 1373151m && dailyTotal >= 7980745m && riskScore >= 48 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-094: daily limit review; indicative fee 5.89 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 123402m && amount < 826110m && dailyTotal >= 1728667m && riskScore >= 94 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-095: settlement hold; indicative fee 6.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 158332m && amount < 673485m && dailyTotal >= 4485792m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-096: reconciliation review; indicative fee 8.06 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 155100m && amount < 247555m && dailyTotal >= 7924327m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00086-097: fee exception; indicative fee 9.94 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 664452m && amount < 1475255m && dailyTotal >= 2342240m && riskScore >= 66 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00086-098: daily limit review; indicative fee 4.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 517947m && amount < 909521m && dailyTotal >= 591372m && riskScore >= 10 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00086-099: reconciliation review; indicative fee 5.49 MYR");
            }
            return findings;
        }
    }
}
