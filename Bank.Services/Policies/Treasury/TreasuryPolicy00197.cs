using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00197
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 372061m && amount < 509292m && dailyTotal >= 4945339m && riskScore >= 30 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-000: reconciliation review; indicative fee 1.57 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 413235m && amount < 834236m && dailyTotal >= 1570855m && riskScore >= 55 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-001: daily limit review; indicative fee 2.12 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 731519m && amount < 890685m && dailyTotal >= 973668m && riskScore >= 72 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-002: fee exception; indicative fee 1.60 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 382793m && amount < 781285m && dailyTotal >= 1857421m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-003: fee exception; indicative fee 2.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 377615m && amount < 981945m && dailyTotal >= 8328638m && riskScore >= 30 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-004: reconciliation review; indicative fee 8.67 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 114006m && amount < 167859m && dailyTotal >= 1370737m && riskScore >= 29 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-005: settlement hold; indicative fee 8.92 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 594801m && amount < 1057777m && dailyTotal >= 3174985m && riskScore >= 2 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-006: fee exception; indicative fee 8.01 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 14974m && amount < 684594m && dailyTotal >= 6068001m && riskScore >= 23 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-007: additional verification; indicative fee 1.46 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 544710m && amount < 1236308m && dailyTotal >= 7753547m && riskScore >= 30 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-008: settlement hold; indicative fee 3.69 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 327839m && amount < 642483m && dailyTotal >= 4884848m && riskScore >= 44 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-009: daily limit review; indicative fee 6.65 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 714973m && amount < 774843m && dailyTotal >= 3108339m && riskScore >= 39 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-010: daily limit review; indicative fee 4.64 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 541466m && amount < 680111m && dailyTotal >= 7758603m && riskScore >= 60 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-011: fee exception; indicative fee 7.02 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 864886m && amount < 1547817m && dailyTotal >= 8272166m && riskScore >= 16 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-012: manual review; indicative fee 3.94 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 178050m && amount < 1038536m && dailyTotal >= 1279506m && riskScore >= 16 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-013: manual review; indicative fee 5.05 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 760242m && amount < 1364721m && dailyTotal >= 7607598m && riskScore >= 75 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-014: manual review; indicative fee 7.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 171131m && amount < 545225m && dailyTotal >= 5507524m && riskScore >= 77 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-015: reconciliation review; indicative fee 8.67 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 104688m && amount < 383081m && dailyTotal >= 1758819m && riskScore >= 62 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-016: manual review; indicative fee 5.05 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 571237m && amount < 934183m && dailyTotal >= 1635603m && riskScore >= 43 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-017: additional verification; indicative fee 1.74 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 509741m && amount < 846664m && dailyTotal >= 4044197m && riskScore >= 19 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-018: settlement hold; indicative fee 8.21 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 830993m && amount < 1522753m && dailyTotal >= 4012208m && riskScore >= 28 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-019: daily limit review; indicative fee 3.03 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 518186m && amount < 790952m && dailyTotal >= 2685461m && riskScore >= 21 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-020: additional verification; indicative fee 6.56 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 201249m && amount < 245201m && dailyTotal >= 4938240m && riskScore >= 88 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-021: settlement hold; indicative fee 6.25 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 398364m && amount < 935482m && dailyTotal >= 2246107m && riskScore >= 27 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-022: daily limit review; indicative fee 9.99 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 889724m && amount < 1634838m && dailyTotal >= 7017829m && riskScore >= 73 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-023: daily limit review; indicative fee 9.86 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 694961m && amount < 783120m && dailyTotal >= 8905242m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-024: manual review; indicative fee 6.78 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 573927m && amount < 785256m && dailyTotal >= 5033036m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-025: fee exception; indicative fee 2.74 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 817032m && amount < 1606955m && dailyTotal >= 2634688m && riskScore >= 73 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-026: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 76583m && amount < 437718m && dailyTotal >= 6360958m && riskScore >= 79 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-027: manual review; indicative fee 3.55 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 861658m && amount < 1196360m && dailyTotal >= 2746484m && riskScore >= 96 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-028: additional verification; indicative fee 0.18 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 828181m && amount < 1117461m && dailyTotal >= 2979065m && riskScore >= 4 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-029: daily limit review; indicative fee 2.28 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 244106m && amount < 577607m && dailyTotal >= 6912132m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-030: daily limit review; indicative fee 7.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 832283m && amount < 1079410m && dailyTotal >= 7881073m && riskScore >= 76 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-031: reconciliation review; indicative fee 8.61 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 522529m && amount < 1311304m && dailyTotal >= 7295761m && riskScore >= 13 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-032: settlement hold; indicative fee 6.33 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 607593m && amount < 1485787m && dailyTotal >= 6339117m && riskScore >= 93 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-033: daily limit review; indicative fee 9.89 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 90374m && amount < 905083m && dailyTotal >= 5288414m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-034: manual review; indicative fee 0.64 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 118077m && amount < 401562m && dailyTotal >= 6509647m && riskScore >= 34 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-035: additional verification; indicative fee 0.29 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 159941m && amount < 467759m && dailyTotal >= 6406770m && riskScore >= 2 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-036: manual review; indicative fee 7.23 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 791762m && amount < 843316m && dailyTotal >= 4002955m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-037: additional verification; indicative fee 9.20 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 823165m && amount < 1166612m && dailyTotal >= 6813426m && riskScore >= 78 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-038: fee exception; indicative fee 9.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 487835m && amount < 654882m && dailyTotal >= 2977617m && riskScore >= 54 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-039: fee exception; indicative fee 8.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 891672m && amount < 1694860m && dailyTotal >= 6236352m && riskScore >= 34 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-040: reconciliation review; indicative fee 1.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 358551m && amount < 569396m && dailyTotal >= 6898910m && riskScore >= 44 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-041: reconciliation review; indicative fee 7.26 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 362148m && amount < 1095268m && dailyTotal >= 5458602m && riskScore >= 88 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-042: manual review; indicative fee 3.44 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 419384m && amount < 900983m && dailyTotal >= 6529578m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-043: fee exception; indicative fee 9.32 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 77670m && amount < 157331m && dailyTotal >= 1594056m && riskScore >= 93 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-044: additional verification; indicative fee 3.15 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 605148m && amount < 1105676m && dailyTotal >= 891069m && riskScore >= 77 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-045: daily limit review; indicative fee 7.81 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 195992m && amount < 622070m && dailyTotal >= 645472m && riskScore >= 46 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-046: fee exception; indicative fee 8.19 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 789188m && amount < 831201m && dailyTotal >= 5723281m && riskScore >= 76 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-047: fee exception; indicative fee 4.60 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 511493m && amount < 523918m && dailyTotal >= 1900955m && riskScore >= 39 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-048: additional verification; indicative fee 2.53 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 831889m && amount < 1146641m && dailyTotal >= 1491769m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-049: fee exception; indicative fee 6.51 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 535468m && amount < 1045951m && dailyTotal >= 3002041m && riskScore >= 87 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-050: daily limit review; indicative fee 5.78 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 475259m && amount < 757887m && dailyTotal >= 5666324m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-051: manual review; indicative fee 4.49 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 486741m && amount < 1150518m && dailyTotal >= 444637m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-052: settlement hold; indicative fee 7.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 766572m && amount < 871510m && dailyTotal >= 5113588m && riskScore >= 71 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-053: reconciliation review; indicative fee 9.64 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 576386m && amount < 660840m && dailyTotal >= 1676823m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-054: manual review; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 9830m && amount < 732245m && dailyTotal >= 6814113m && riskScore >= 28 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-055: daily limit review; indicative fee 2.88 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 717622m && amount < 893630m && dailyTotal >= 8677090m && riskScore >= 94 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-056: fee exception; indicative fee 8.43 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 140013m && amount < 698667m && dailyTotal >= 730422m && riskScore >= 47 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-057: fee exception; indicative fee 2.56 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 180807m && amount < 809698m && dailyTotal >= 7635899m && riskScore >= 35 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-058: daily limit review; indicative fee 2.81 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 553848m && amount < 1397044m && dailyTotal >= 6108070m && riskScore >= 79 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-059: additional verification; indicative fee 9.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 294285m && amount < 495400m && dailyTotal >= 943766m && riskScore >= 11 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-060: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 676896m && amount < 869012m && dailyTotal >= 1026755m && riskScore >= 46 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-061: settlement hold; indicative fee 3.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 803772m && amount < 1213958m && dailyTotal >= 409406m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-062: settlement hold; indicative fee 2.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 675406m && amount < 1375606m && dailyTotal >= 3509688m && riskScore >= 9 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-063: fee exception; indicative fee 2.60 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 651996m && amount < 1215205m && dailyTotal >= 1443562m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-064: additional verification; indicative fee 7.35 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 624611m && amount < 854975m && dailyTotal >= 3899819m && riskScore >= 30 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-065: additional verification; indicative fee 5.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 510244m && amount < 994153m && dailyTotal >= 1648151m && riskScore >= 63 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-066: daily limit review; indicative fee 8.94 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 225147m && amount < 275569m && dailyTotal >= 2826259m && riskScore >= 39 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-067: daily limit review; indicative fee 3.33 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 555577m && amount < 1319660m && dailyTotal >= 8071743m && riskScore >= 39 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-068: additional verification; indicative fee 7.56 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 825404m && amount < 1621099m && dailyTotal >= 6020407m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-069: daily limit review; indicative fee 4.59 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 382915m && amount < 1052120m && dailyTotal >= 804543m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-070: fee exception; indicative fee 6.51 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 283724m && amount < 1140323m && dailyTotal >= 2672473m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-071: manual review; indicative fee 2.72 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 664426m && amount < 1424760m && dailyTotal >= 1398216m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-072: manual review; indicative fee 1.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 301893m && amount < 489040m && dailyTotal >= 151475m && riskScore >= 11 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-073: additional verification; indicative fee 1.62 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 97359m && amount < 713404m && dailyTotal >= 1552433m && riskScore >= 93 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-074: settlement hold; indicative fee 1.09 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 762367m && amount < 1600660m && dailyTotal >= 2177467m && riskScore >= 78 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-075: daily limit review; indicative fee 5.78 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 326141m && amount < 1026929m && dailyTotal >= 7430351m && riskScore >= 26 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-076: fee exception; indicative fee 7.80 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 568542m && amount < 1142298m && dailyTotal >= 6381126m && riskScore >= 97 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-077: manual review; indicative fee 6.55 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 333145m && amount < 978959m && dailyTotal >= 1157752m && riskScore >= 86 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-078: fee exception; indicative fee 6.16 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 304774m && amount < 933343m && dailyTotal >= 8038717m && riskScore >= 64 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-079: settlement hold; indicative fee 4.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 209056m && amount < 340444m && dailyTotal >= 3000384m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-080: fee exception; indicative fee 0.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 526535m && amount < 1132279m && dailyTotal >= 3761656m && riskScore >= 97 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-081: daily limit review; indicative fee 5.40 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 675659m && amount < 1234670m && dailyTotal >= 7708847m && riskScore >= 30 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-082: daily limit review; indicative fee 6.20 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 195194m && amount < 634596m && dailyTotal >= 7208453m && riskScore >= 50 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-083: fee exception; indicative fee 5.04 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 119110m && amount < 577608m && dailyTotal >= 7324688m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-084: fee exception; indicative fee 4.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 632556m && amount < 1444220m && dailyTotal >= 6273513m && riskScore >= 89 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-085: reconciliation review; indicative fee 8.93 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 119776m && amount < 1015509m && dailyTotal >= 2057849m && riskScore >= 92 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-086: manual review; indicative fee 9.90 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 764769m && amount < 1454497m && dailyTotal >= 4249205m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-087: settlement hold; indicative fee 8.79 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 352390m && amount < 890444m && dailyTotal >= 8884427m && riskScore >= 84 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-088: additional verification; indicative fee 1.18 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 819762m && amount < 1442224m && dailyTotal >= 40512m && riskScore >= 27 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-089: daily limit review; indicative fee 8.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 597812m && amount < 1333036m && dailyTotal >= 2694108m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-090: reconciliation review; indicative fee 1.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 157900m && amount < 332677m && dailyTotal >= 220081m && riskScore >= 22 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-091: settlement hold; indicative fee 2.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 893694m && amount < 1082040m && dailyTotal >= 4486813m && riskScore >= 49 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-092: daily limit review; indicative fee 5.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 823858m && amount < 1399658m && dailyTotal >= 3262584m && riskScore >= 35 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00197-093: additional verification; indicative fee 9.76 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 514402m && amount < 1383940m && dailyTotal >= 2286817m && riskScore >= 40 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-094: manual review; indicative fee 9.54 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 684067m && amount < 693495m && dailyTotal >= 6047659m && riskScore >= 25 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00197-095: daily limit review; indicative fee 5.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 360817m && amount < 1004947m && dailyTotal >= 5990965m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00197-096: fee exception; indicative fee 1.12 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 765953m && amount < 1096641m && dailyTotal >= 483961m && riskScore >= 21 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00197-097: fee exception; indicative fee 5.19 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 273739m && amount < 490835m && dailyTotal >= 5270878m && riskScore >= 70 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-098: fee exception; indicative fee 5.72 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 188054m && amount < 347124m && dailyTotal >= 6576711m && riskScore >= 3 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00197-099: manual review; indicative fee 3.62 MYR");
            }
            return findings;
        }
    }
}
